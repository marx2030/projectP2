using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace projectP
{
    public partial class MainWindow : Window
    {
        // Data Collections
        private ObservableCollection<Team> Teams { get; set; }
        private ObservableCollection<Player> Players { get; set; }
        private ObservableCollection<Fixture> Fixtures { get; set; }
        private ObservableCollection<Match> ActiveMatches { get; set; }
        private ObservableCollection<Standing> Standings { get; set; }
        private ObservableCollection<TeamScore> TeamScores { get; set; }

        // Tournament State
        private bool isTournamentActive = false;
        private int currentMatchIndex = 0;
        private int totalMatches = 0;
        private int completedMatches = 0;
        private Fixture currentFixture;

        // Edit State
        private Team editingTeam;
        private Player editingPlayer;
        private bool isEditMode = false;

        public MainWindow()
        {
            InitializeComponent();

            // Initialize collections
            Teams = new ObservableCollection<Team>();
            Players = new ObservableCollection<Player>();
            Fixtures = new ObservableCollection<Fixture>();
            ActiveMatches = new ObservableCollection<Match>();
            Standings = new ObservableCollection<Standing>();
            TeamScores = new ObservableCollection<TeamScore>();

            // Set up data contexts using FindControl
            GetTeamsListBox().ItemsSource = Teams;
            GetPlayersListBox().ItemsSource = Players;
            GetTeamSelector().ItemsSource = Teams;

            // Disable buttons initially
            GetStartTournamentButton().IsEnabled = false;
            GetShowResultsButton().IsEnabled = false;
            GetQuickWinTeamA().IsVisible = false;
            GetQuickWinTeamB().IsVisible = false;

            // Hide dialog initially
            GetResultsDialogOverlay().IsVisible = false;

            // Initialize with sample data
            LoadSampleData();

            // Attach event handlers after the window is loaded
            this.Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, EventArgs e)
        {
            // Set up event handlers - now all controls should be available
            try
            {
                GetAddTeamButton().Click += AddTeamButton_Click;
                GetAddPlayerButton().Click += AddPlayerButton_Click;
                GetShufflePlayersButton().Click += ShufflePlayersButton_Click;
                GetGenerateFixturesButton().Click += GenerateFixturesButton_Click;
                GetStartTournamentButton().Click += StartTournamentButton_Click;
                GetShowResultsButton().Click += ShowResultsButton_Click;
                GetQuickWinTeamA().Click += QuickWinTeamA_Click;
                GetQuickWinTeamB().Click += QuickWinTeamB_Click;

                var closeButton = GetCloseResultsDialog();
                if (closeButton != null)
                {
                    closeButton.Click += CloseResultsDialog_Click;
                }
                else
                {
                    Console.WriteLine("CloseResultsDialog button not found");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error attaching event handlers: {ex.Message}");
            }
        }

        // Helper methods to get controls - these avoid ambiguity with auto-generated fields
        private TextBox GetTeamNameInput() => this.FindControl<TextBox>("TeamNameInput");
        private Button GetAddTeamButton() => this.FindControl<Button>("AddTeamButton");
        private TextBox GetPlayerNameInput() => this.FindControl<TextBox>("PlayerNameInput");
        private ComboBox GetTeamSelector() => this.FindControl<ComboBox>("TeamSelector");
        private Button GetAddPlayerButton() => this.FindControl<Button>("AddPlayerButton");
        private ListBox GetTeamsListBox() => this.FindControl<ListBox>("TeamsListBox");
        private ListBox GetPlayersListBox() => this.FindControl<ListBox>("PlayersListBox");
        private NumericUpDown GetGamesPerMatchControl() => this.FindControl<NumericUpDown>("GamesPerMatchControl");

        private Button GetShufflePlayersButton() => this.FindControl<Button>("ShufflePlayersButton");
        private Button GetGenerateFixturesButton() => this.FindControl<Button>("GenerateFixturesButton");
        private StackPanel GetFixturesPanel() => this.FindControl<StackPanel>("FixturesPanel");
        private Button GetStartTournamentButton() => this.FindControl<Button>("StartTournamentButton");

        private TextBlock GetMatchProgressText() => this.FindControl<TextBlock>("MatchProgressText");
        private TextBlock GetTournamentProgressText() => this.FindControl<TextBlock>("TournamentProgressText");
        private StackPanel GetMatchesPanel() => this.FindControl<StackPanel>("MatchesPanel");
        private Button GetQuickWinTeamA() => this.FindControl<Button>("QuickWinTeamA");
        private Button GetQuickWinTeamB() => this.FindControl<Button>("QuickWinTeamB");

        private TextBlock GetTournamentNameDisplay() => this.FindControl<TextBlock>("TournamentNameDisplay");
        private TextBlock GetTournamentStatusDisplay() => this.FindControl<TextBlock>("TournamentStatusDisplay");
        private ListBox GetStandingsListBox() => this.FindControl<ListBox>("StandingsListBox");
        private TextBlock GetTotalStatsDisplay() => this.FindControl<TextBlock>("TotalStatsDisplay");
        private Border GetWinnerBanner() => this.FindControl<Border>("WinnerBanner");
        private TextBlock GetWinnerTeamNameDisplay() => this.FindControl<TextBlock>("WinnerTeamNameDisplay");
        private TextBlock GetWinnerPointsDisplay() => this.FindControl<TextBlock>("WinnerPointsDisplay");
        private Button GetShowResultsButton() => this.FindControl<Button>("ShowResultsButton");

        private TextBlock GetStatusText() => this.FindControl<TextBlock>("StatusText");
        private TextBlock GetGameStatusText() => this.FindControl<TextBlock>("GameStatusText");

        private Border GetResultsDialogOverlay() => this.FindControl<Border>("ResultsDialogOverlay");
        private StackPanel GetResultsPanel() => this.FindControl<StackPanel>("ResultsPanel");
        private Button GetCloseResultsDialog() => this.FindControl<Button>("CloseResultsDialog");

        private void AddTeamButton_Click(object sender, RoutedEventArgs e)
        {
            var teamNameInput = GetTeamNameInput();
            var addTeamButton = GetAddTeamButton();
            var teamSelector = GetTeamSelector();
            var statusTextAddTeam = GetStatusText();

            if (teamNameInput == null || addTeamButton == null || teamSelector == null || statusTextAddTeam == null)
                return;

            if (!string.IsNullOrWhiteSpace(teamNameInput.Text))
            {
                if (isEditMode && editingTeam != null)
                {
                    // Update existing team
                    editingTeam.Name = teamNameInput.Text;
                    statusTextAddTeam.Text = $"Team updated to '{editingTeam.Name}'";

                    // Reset edit mode
                    isEditMode = false;
                    editingTeam = null;
                    addTeamButton.Content = "➕ Add Team";

                    // Refresh team selector
                    teamSelector.ItemsSource = null;
                    teamSelector.ItemsSource = Teams;
                }
                else
                {
                    // Add new team
                    var team = new Team
                    {
                        Name = teamNameInput.Text,
                        Id = Teams.Count + 1
                    };

                    Teams.Add(team);
                    statusTextAddTeam.Text = $"Team '{team.Name}' added successfully";
                }

                teamNameInput.Text = string.Empty;
                UpdateTabEnableStates();
            }
            else
            {
                statusTextAddTeam.Text = "Please enter a team name";
            }
        }

        private void AddPlayerButton_Click(object sender, RoutedEventArgs e)
        {
            var playerNameInput = GetPlayerNameInput();
            var teamSelector = GetTeamSelector();
            var addPlayerButton = GetAddPlayerButton();
            var statusTextAddPlayer = GetStatusText();

            if (playerNameInput == null || teamSelector == null || addPlayerButton == null || statusTextAddPlayer == null)
                return;

            if (string.IsNullOrWhiteSpace(playerNameInput.Text))
            {
                statusTextAddPlayer.Text = "Please enter a player name";
                return;
            }

            if (teamSelector.SelectedItem == null)
            {
                statusTextAddPlayer.Text = "Please select a team";
                return;
            }

            var selectedTeam = teamSelector.SelectedItem as Team;

            if (isEditMode && editingPlayer != null)
            {
                // Update existing player
                editingPlayer.Name = playerNameInput.Text;
                editingPlayer.Team = selectedTeam.Name;
                editingPlayer.TeamId = selectedTeam.Id;

                statusTextAddPlayer.Text = $"Player updated to '{editingPlayer.Name}'";

                // Reset edit mode
                isEditMode = false;
                editingPlayer = null;
                addPlayerButton.Content = "➕ Add Player";
            }
            else
            {
                // Add new player
                var player = new Player
                {
                    Name = playerNameInput.Text,
                    Team = selectedTeam.Name,
                    TeamId = selectedTeam.Id,
                    Id = Players.Count + 1
                };

                Players.Add(player);
                statusTextAddPlayer.Text = $"Player '{player.Name}' added to {player.Team}";

                // Update team's player count
                selectedTeam.PlayerCount++;
            }

            playerNameInput.Text = string.Empty;
            teamSelector.SelectedItem = null;

            UpdateTabEnableStates();
        }

        private void EditTeamButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag != null)
            {
                int teamId = (int)button.Tag;
                editingTeam = Teams.FirstOrDefault(t => t.Id == teamId);

                if (editingTeam != null)
                {
                    var teamNameInput = GetTeamNameInput();
                    var addTeamButton = GetAddTeamButton();
                    var statusTextEditTeam = GetStatusText();

                    if (teamNameInput != null && addTeamButton != null && statusTextEditTeam != null)
                    {
                        teamNameInput.Text = editingTeam.Name;
                        isEditMode = true;
                        addTeamButton.Content = "✏️ Update Team";
                        statusTextEditTeam.Text = $"Editing team: {editingTeam.Name}";
                    }
                }
            }
        }

        private void DeleteTeamButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag != null)
            {
                int teamId = (int)button.Tag;
                var team = Teams.FirstOrDefault(t => t.Id == teamId);

                if (team != null)
                {
                    // Check if team has players
                    var teamPlayers = Players.Where(p => p.TeamId == teamId).ToList();
                    if (teamPlayers.Any())
                    {
                        var statusTextDeleteError = GetStatusText();
                        if (statusTextDeleteError != null)
                            statusTextDeleteError.Text = $"Cannot delete {team.Name} - it has {teamPlayers.Count} player(s)";
                        return;
                    }

                    Teams.Remove(team);

                    var statusTextDeleteSuccess = GetStatusText();
                    if (statusTextDeleteSuccess != null)
                        statusTextDeleteSuccess.Text = $"Team '{team.Name}' deleted";

                    // Refresh team selector
                    var teamSelector = GetTeamSelector();
                    if (teamSelector != null)
                    {
                        teamSelector.ItemsSource = null;
                        teamSelector.ItemsSource = Teams;
                    }

                    UpdateTabEnableStates();
                }
            }
        }

        private void EditPlayerButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag != null)
            {
                int playerId = (int)button.Tag;
                editingPlayer = Players.FirstOrDefault(p => p.Id == playerId);

                if (editingPlayer != null)
                {
                    var playerNameInput = GetPlayerNameInput();
                    var teamSelector = GetTeamSelector();
                    var addPlayerButton = GetAddPlayerButton();
                    var statusTextEditPlayer = GetStatusText();

                    if (playerNameInput != null && teamSelector != null && addPlayerButton != null && statusTextEditPlayer != null)
                    {
                        playerNameInput.Text = editingPlayer.Name;

                        // Select the player's team in combobox
                        var team = Teams.FirstOrDefault(t => t.Name == editingPlayer.Team);
                        if (team != null)
                        {
                            teamSelector.SelectedItem = team;
                        }

                        isEditMode = true;
                        addPlayerButton.Content = "✏️ Update Player";
                        statusTextEditPlayer.Text = $"Editing player: {editingPlayer.Name}";
                    }
                }
            }
        }

        private void DeletePlayerButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag != null)
            {
                int playerId = (int)button.Tag;
                var player = Players.FirstOrDefault(p => p.Id == playerId);

                if (player != null)
                {
                    // Update team's player count
                    var team = Teams.FirstOrDefault(t => t.Id == player.TeamId);
                    if (team != null)
                    {
                        team.PlayerCount--;
                    }

                    Players.Remove(player);

                    var statusTextDeletePlayer = GetStatusText();
                    if (statusTextDeletePlayer != null)
                        statusTextDeletePlayer.Text = $"Player '{player.Name}' deleted";

                    UpdateTabEnableStates();
                }
            }
        }

        private void ShufflePlayersButton_Click(object sender, RoutedEventArgs e)
        {
            if (Players.Count < 2)
            {
                var statusTextShuffleError = GetStatusText();
                if (statusTextShuffleError != null)
                    statusTextShuffleError.Text = "Need at least 2 players to shuffle";
                return;
            }

            var random = new Random();
            var shuffled = Players.OrderBy(x => random.Next()).ToList();
            Players.Clear();
            foreach (var player in shuffled)
            {
                Players.Add(player);
            }

            var statusTextShuffleSuccess = GetStatusText();
            if (statusTextShuffleSuccess != null)
                statusTextShuffleSuccess.Text = "Players shuffled successfully";
        }

        private void GenerateFixturesButton_Click(object sender, RoutedEventArgs e)
        {
            if (Players.Count < 2)
            {
                var statusTextGenerateError = GetStatusText();
                if (statusTextGenerateError != null)
                    statusTextGenerateError.Text = "Need at least 2 players to generate fixtures";
                return;
            }

            Fixtures.Clear();
            var fixturesPanel = GetFixturesPanel();
            if (fixturesPanel != null)
                fixturesPanel.Children.Clear();

            // Group players by team for team-based matches
            var playersByTeam = Players.GroupBy(p => p.Team).ToList();

            // Generate fixtures (round-robin style)
            for (int i = 0; i < playersByTeam.Count; i++)
            {
                for (int j = i + 1; j < playersByTeam.Count; j++)
                {
                    var teamA = playersByTeam[i].Key;
                    var teamB = playersByTeam[j].Key;

                    var fixture = new Fixture
                    {
                        Id = Fixtures.Count + 1,
                        TeamA = teamA,
                        TeamB = teamB,
                        PlayersA = playersByTeam[i].ToList(),
                        PlayersB = playersByTeam[j].ToList(),
                        GamesPerMatch = GetGamesPerMatchControl() != null ? (int)GetGamesPerMatchControl().Value : 3,
                        ScoreA = 0,
                        ScoreB = 0,
                        IsCompleted = false
                    };

                    Fixtures.Add(fixture);

                    // Create visual fixture card
                    var fixtureCard = CreateFixtureCard(fixture);
                    if (fixturesPanel != null)
                        fixturesPanel.Children.Add(fixtureCard);
                }
            }

            totalMatches = Fixtures.Count;

            var statusTextGenerateSuccess = GetStatusText();
            if (statusTextGenerateSuccess != null)
                statusTextGenerateSuccess.Text = $"Generated {Fixtures.Count} fixtures";

            // Enable Start Tournament button
            var startButton = GetStartTournamentButton();
            if (startButton != null)
                startButton.IsEnabled = true;
        }

        private Border CreateFixtureCard(Fixture fixture)
        {
            var card = new Border
            {
                Background = Avalonia.Media.Brush.Parse("#F8F9FA"),
                CornerRadius = new CornerRadius(8),
                BorderBrush = Avalonia.Media.Brush.Parse("#E0E0E0"),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(15),
                Margin = new Thickness(0, 0, 0, 10)
            };

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));

            // Team A
            var teamAPanel = new StackPanel();
            teamAPanel.Children.Add(new TextBlock
            {
                Text = fixture.TeamA,
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Foreground = Avalonia.Media.Brush.Parse("#3498DB"),
                FontSize = 16
            });

            foreach (var player in fixture.PlayersA)
            {
                teamAPanel.Children.Add(new TextBlock
                {
                    Text = $"  • {player.Name}",
                    Foreground = Avalonia.Media.Brush.Parse("#2C3E50"),
                    FontSize = 12,
                    Margin = new Thickness(0, 2, 0, 0)
                });
            }

            // VS Badge
            var vsBorder = new Border
            {
                Background = Avalonia.Media.Brush.Parse("#3498DB"),
                CornerRadius = new CornerRadius(15),
                Padding = new Thickness(10, 5),
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
            };
            vsBorder.Child = new TextBlock
            {
                Text = "VS",
                Foreground = Avalonia.Media.Brushes.White,
                FontWeight = Avalonia.Media.FontWeight.Bold
            };

            // Team B
            var teamBPanel = new StackPanel();
            teamBPanel.Children.Add(new TextBlock
            {
                Text = fixture.TeamB,
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Foreground = Avalonia.Media.Brush.Parse("#3498DB"),
                FontSize = 16,
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right
            });

            foreach (var player in fixture.PlayersB)
            {
                teamBPanel.Children.Add(new TextBlock
                {
                    Text = $"{player.Name} •",
                    Foreground = Avalonia.Media.Brush.Parse("#2C3E50"),
                    FontSize = 12,
                    Margin = new Thickness(0, 2, 0, 0),
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right
                });
            }

            grid.Children.Add(teamAPanel);
            Grid.SetColumn(teamAPanel, 0);

            grid.Children.Add(vsBorder);
            Grid.SetColumn(vsBorder, 1);

            grid.Children.Add(teamBPanel);
            Grid.SetColumn(teamBPanel, 2);

            card.Child = grid;
            return card;
        }

        private void StartTournamentButton_Click(object sender, RoutedEventArgs e)
        {
            if (Fixtures.Count == 0)
            {
                var statusTextStartError = GetStatusText();
                if (statusTextStartError != null)
                    statusTextStartError.Text = "Generate fixtures first";
                return;
            }

            isTournamentActive = true;
            currentMatchIndex = 0;
            completedMatches = 0;

            var mainTabControl = this.FindControl<TabControl>("MainTabControl");
            if (mainTabControl != null && mainTabControl.ItemCount >= 4)
            {
                var liveMatchesTab = mainTabControl.Items[2] as TabItem;
                var standingsTab = mainTabControl.Items[3] as TabItem;

                if (liveMatchesTab != null) liveMatchesTab.IsEnabled = true;
                if (standingsTab != null) standingsTab.IsEnabled = true;

                mainTabControl.SelectedIndex = 2;
            }

            InitializeStandings();
            InitializeTeamScores();
            LoadNextMatch();

            var tournamentNameDisplay = GetTournamentNameDisplay();
            var tournamentStatusDisplay = GetTournamentStatusDisplay();
            var gameStatusText = GetGameStatusText();
            var statusTextStartSuccess = GetStatusText();

            if (tournamentNameDisplay != null)
                tournamentNameDisplay.Text = $"Tournament {DateTime.Now:yyyy-MM-dd}";
            if (tournamentStatusDisplay != null)
                tournamentStatusDisplay.Text = "In Progress";
            if (gameStatusText != null)
                gameStatusText.Text = "Tournament Active";
            if (statusTextStartSuccess != null)
                statusTextStartSuccess.Text = "Tournament started!";

            UpdateProgressDisplay();
        }

        private void InitializeStandings()
        {
            Standings.Clear();

            var teamStats = Players.GroupBy(p => p.Team)
                                   .Select(g => new Standing
                                   {
                                       TeamName = g.Key,
                                       Wins = 0,
                                       Losses = 0,
                                       Points = 0,
                                       TotalScore = 0,
                                       Rank = 0
                                   })
                                   .OrderBy(s => s.TeamName)
                                   .ToList();

            for (int i = 0; i < teamStats.Count; i++)
            {
                teamStats[i].Rank = i + 1;
                Standings.Add(teamStats[i]);
            }

            var standingsListBox = GetStandingsListBox();
            if (standingsListBox != null)
                standingsListBox.ItemsSource = Standings;
        }

        private void InitializeTeamScores()
        {
            TeamScores.Clear();

            foreach (var team in Teams)
            {
                TeamScores.Add(new TeamScore
                {
                    TeamName = team.Name,
                    MatchesPlayed = 0,
                    TotalScore = 0,
                    Wins = 0,
                    Losses = 0
                });
            }
        }

        private void LoadNextMatch()
        {
            if (currentMatchIndex >= Fixtures.Count)
            {
                EndTournament();
                return;
            }

            currentFixture = Fixtures[currentMatchIndex];

            var matchCard = CreateMatchCard(currentFixture);
            var matchesPanel = GetMatchesPanel();
            if (matchesPanel != null)
            {
                matchesPanel.Children.Clear();
                matchesPanel.Children.Add(matchCard);
            }

            // Show quick win buttons
            var quickWinA = GetQuickWinTeamA();
            var quickWinB = GetQuickWinTeamB();

            if (quickWinA != null) quickWinA.IsVisible = true;
            if (quickWinB != null) quickWinB.IsVisible = true;

            UpdateProgressDisplay();
        }

        // NEW two-column CreateMatchCard method - KEEP THIS ONE
        private Border CreateMatchCard(Fixture fixture)
        {
            var card = new Border
            {
                Background = Avalonia.Media.Brushes.White,
                CornerRadius = new CornerRadius(8),
                BorderBrush = Avalonia.Media.Brush.Parse("#E0E0E0"),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(20),
                Margin = new Thickness(0, 0, 0, 10)
            };

            var mainPanel = new StackPanel();
            mainPanel.Spacing = 15;

            // Match header
            mainPanel.Children.Add(new TextBlock
            {
                Text = $"Match {currentMatchIndex + 1} of {Fixtures.Count}",
                FontWeight = Avalonia.Media.FontWeight.SemiBold,
                Foreground = Avalonia.Media.Brush.Parse("#7F8C8D"),
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 5)
            });

            // Two-column grid for teams and players
            var teamsGrid = new Grid();
            teamsGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            teamsGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));

            // Left column - Team A
            var leftColumn = new StackPanel();
            leftColumn.Spacing = 10;
            leftColumn.Margin = new Thickness(0, 0, 5, 0);

            // Team A header
            var teamABorder = new Border
            {
                Background = Avalonia.Media.Brush.Parse("#3498DB"),
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(15),
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch
            };
            teamABorder.Child = new TextBlock
            {
                Text = fixture.TeamA,
                FontSize = 18,
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Foreground = Avalonia.Media.Brushes.White,
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
            };
            leftColumn.Children.Add(teamABorder);

            // Team A players
            foreach (var player in fixture.PlayersA)
            {
                var playerBorder = new Border
                {
                    Background = Avalonia.Media.Brush.Parse("#F8F9FA"),
                    CornerRadius = new CornerRadius(4),
                    Padding = new Thickness(10),
                    BorderBrush = Avalonia.Media.Brush.Parse("#E0E0E0"),
                    BorderThickness = new Thickness(1),
                    Margin = new Thickness(5, 0, 5, 0)
                };
                playerBorder.Child = new TextBlock
                {
                    Text = player.Name,
                    Foreground = Avalonia.Media.Brush.Parse("#2C3E50"),
                    FontSize = 13,
                    FontWeight = Avalonia.Media.FontWeight.Medium,
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
                };
                leftColumn.Children.Add(playerBorder);
            }

            // Right column - Team B
            var rightColumn = new StackPanel();
            rightColumn.Spacing = 10;
            rightColumn.Margin = new Thickness(5, 0, 0, 0);

            // Team B header
            var teamBBorder = new Border
            {
                Background = Avalonia.Media.Brush.Parse("#3498DB"),
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(15),
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch
            };
            teamBBorder.Child = new TextBlock
            {
                Text = fixture.TeamB,
                FontSize = 18,
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Foreground = Avalonia.Media.Brushes.White,
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
            };
            rightColumn.Children.Add(teamBBorder);

            // Team B players
            foreach (var player in fixture.PlayersB)
            {
                var playerBorder = new Border
                {
                    Background = Avalonia.Media.Brush.Parse("#F8F9FA"),
                    CornerRadius = new CornerRadius(4),
                    Padding = new Thickness(10),
                    BorderBrush = Avalonia.Media.Brush.Parse("#E0E0E0"),
                    BorderThickness = new Thickness(1),
                    Margin = new Thickness(5, 0, 5, 0)
                };
                playerBorder.Child = new TextBlock
                {
                    Text = player.Name,
                    Foreground = Avalonia.Media.Brush.Parse("#2C3E50"),
                    FontSize = 13,
                    FontWeight = Avalonia.Media.FontWeight.Medium,
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
                };
                rightColumn.Children.Add(playerBorder);
            }

            // Add columns to grid
            teamsGrid.Children.Add(leftColumn);
            Grid.SetColumn(leftColumn, 0);

            teamsGrid.Children.Add(rightColumn);
            Grid.SetColumn(rightColumn, 1);

            mainPanel.Children.Add(teamsGrid);

            // VS Separator
            var vsSeparator = new Border
            {
                Background = Avalonia.Media.Brush.Parse("#E0E0E0"),
                Height = 1,
                Margin = new Thickness(20, 5, 20, 5)
            };
            mainPanel.Children.Add(vsSeparator);

            // Score display
            var scorePanel = new StackPanel
            {
                Orientation = Avalonia.Layout.Orientation.Horizontal,
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                Spacing = 60
            };

            // Team A score
            var teamAScorePanel = new StackPanel
            {
                Orientation = Avalonia.Layout.Orientation.Vertical,
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
            };

            var teamAScoreText = new TextBlock
            {
                Text = fixture.ScoreA.ToString(),
                FontSize = 36,
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Foreground = Avalonia.Media.Brush.Parse("#3498DB"),
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
            };

            teamAScorePanel.Children.Add(new TextBlock
            {
                Text = "SCORE",
                FontWeight = Avalonia.Media.FontWeight.SemiBold,
                Foreground = Avalonia.Media.Brush.Parse("#7F8C8D"),
                FontSize = 11,
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
            });
            teamAScorePanel.Children.Add(teamAScoreText);

            // Team B score
            var teamBScorePanel = new StackPanel
            {
                Orientation = Avalonia.Layout.Orientation.Vertical,
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
            };

            var teamBScoreText = new TextBlock
            {
                Text = fixture.ScoreB.ToString(),
                FontSize = 36,
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Foreground = Avalonia.Media.Brush.Parse("#3498DB"),
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
            };

            teamBScorePanel.Children.Add(new TextBlock
            {
                Text = "SCORE",
                FontWeight = Avalonia.Media.FontWeight.SemiBold,
                Foreground = Avalonia.Media.Brush.Parse("#7F8C8D"),
                FontSize = 11,
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
            });
            teamBScorePanel.Children.Add(teamBScoreText);

            scorePanel.Children.Add(teamAScorePanel);
            scorePanel.Children.Add(teamBScorePanel);
            mainPanel.Children.Add(scorePanel);

            card.Child = mainPanel;
            return card;
        }

        private void QuickWinTeamA_Click(object sender, RoutedEventArgs e)
        {
            if (currentFixture != null && !currentFixture.IsCompleted)
            {
                // Set score: Team A wins all games
                currentFixture.ScoreA = currentFixture.GamesPerMatch;
                currentFixture.ScoreB = 0;
                currentFixture.IsCompleted = true;

                // Update standings
                UpdateStandings(currentFixture.TeamA, currentFixture.TeamB,
                              currentFixture.ScoreA, currentFixture.ScoreB);

                // Update team scores
                UpdateTeamScores(currentFixture.TeamA, currentFixture.ScoreA);
                UpdateTeamScores(currentFixture.TeamB, currentFixture.ScoreB);

                // Move to next match
                currentMatchIndex++;
                completedMatches++;

                if (currentMatchIndex < Fixtures.Count)
                {
                    LoadNextMatch();
                }
                else
                {
                    EndTournament();
                }

                UpdateProgressDisplay();

                var statusTextWinA = GetStatusText();
                if (statusTextWinA != null)
                    statusTextWinA.Text = $"{currentFixture.TeamA} wins!";
            }
        }

        private void QuickWinTeamB_Click(object sender, RoutedEventArgs e)
        {
            if (currentFixture != null && !currentFixture.IsCompleted)
            {
                // Set score: Team B wins all games
                currentFixture.ScoreA = 0;
                currentFixture.ScoreB = currentFixture.GamesPerMatch;
                currentFixture.IsCompleted = true;

                // Update standings
                UpdateStandings(currentFixture.TeamA, currentFixture.TeamB,
                              currentFixture.ScoreA, currentFixture.ScoreB);

                // Update team scores
                UpdateTeamScores(currentFixture.TeamA, currentFixture.ScoreA);
                UpdateTeamScores(currentFixture.TeamB, currentFixture.ScoreB);

                // Move to next match
                currentMatchIndex++;
                completedMatches++;

                if (currentMatchIndex < Fixtures.Count)
                {
                    LoadNextMatch();
                }
                else
                {
                    EndTournament();
                }

                UpdateProgressDisplay();

                var statusTextWinB = GetStatusText();
                if (statusTextWinB != null)
                    statusTextWinB.Text = $"{currentFixture.TeamB} wins!";
            }
        }

        private void UpdateStandings(string teamA, string teamB, int scoreA, int scoreB)
        {
            var standingA = Standings.FirstOrDefault(s => s.TeamName == teamA);
            var standingB = Standings.FirstOrDefault(s => s.TeamName == teamB);

            if (standingA != null && standingB != null)
            {
                // Update scores
                standingA.TotalScore += scoreA;
                standingB.TotalScore += scoreB;

                if (scoreA > scoreB)
                {
                    // Team A wins
                    standingA.Wins++;
                    standingA.Points += 3;
                    standingB.Losses++;
                }
                else if (scoreB > scoreA)
                {
                    // Team B wins
                    standingB.Wins++;
                    standingB.Points += 3;
                    standingA.Losses++;
                }
                else
                {
                    // Draw
                    standingA.Points += 1;
                    standingB.Points += 1;
                }
            }

            // Update rankings
            var sorted = Standings.OrderByDescending(s => s.Points)
                                  .ThenByDescending(s => s.Wins)
                                  .ThenByDescending(s => s.TotalScore)
                                  .ToList();

            for (int i = 0; i < sorted.Count; i++)
            {
                sorted[i].Rank = i + 1;
            }

            // Refresh standings display
            var standingsListBox = GetStandingsListBox();
            if (standingsListBox != null)
            {
                standingsListBox.ItemsSource = null;
                standingsListBox.ItemsSource = Standings;
            }
        }

        private void UpdateTeamScores(string teamName, int score)
        {
            var teamScore = TeamScores.FirstOrDefault(ts => ts.TeamName == teamName);
            if (teamScore != null)
            {
                teamScore.MatchesPlayed++;
                teamScore.TotalScore += score;
                if (score > 0) teamScore.Wins++;
                else teamScore.Losses++;
            }
        }

        private void UpdateProgressDisplay()
        {
            if (totalMatches > 0)
            {
                var matchProgressText = GetMatchProgressText();
                var tournamentProgressText = GetTournamentProgressText();
                var totalStatsDisplay = GetTotalStatsDisplay();

                if (matchProgressText != null)
                    matchProgressText.Text = $"Match {currentMatchIndex + 1} of {totalMatches}";

                int progressPercent = (int)((double)completedMatches / totalMatches * 100);

                if (tournamentProgressText != null)
                    tournamentProgressText.Text = $"{progressPercent}% Complete";

                if (totalStatsDisplay != null)
                    totalStatsDisplay.Text = $"Total Matches: {totalMatches} | Completed: {completedMatches} | {progressPercent}%";
            }
        }

        private void EndTournament()
        {
            isTournamentActive = false;

            // Find winner
            var winner = Standings.OrderByDescending(s => s.Points)
                                  .ThenByDescending(s => s.Wins)
                                  .ThenByDescending(s => s.TotalScore)
                                  .FirstOrDefault();

            if (winner != null)
            {
                var winnerTeamNameDisplay = GetWinnerTeamNameDisplay();
                var winnerPointsDisplay = GetWinnerPointsDisplay();
                var winnerBanner = GetWinnerBanner();
                var tournamentStatusDisplay = GetTournamentStatusDisplay();
                var statusTextEnd = GetStatusText();
                var gameStatusText = GetGameStatusText();

                if (winnerTeamNameDisplay != null)
                    winnerTeamNameDisplay.Text = winner.TeamName;
                if (winnerPointsDisplay != null)
                    winnerPointsDisplay.Text = $"Points: {winner.Points} | Wins: {winner.Wins} | Score: {winner.TotalScore}";
                if (winnerBanner != null)
                    winnerBanner.IsVisible = true;
                if (tournamentStatusDisplay != null)
                    tournamentStatusDisplay.Text = "Completed";
                if (statusTextEnd != null)
                    statusTextEnd.Text = $"Tournament completed! Winner: {winner.TeamName}";
                if (gameStatusText != null)
                    gameStatusText.Text = "Tournament Ended";
            }

            // Enable Show Results button
            var showResultsButton = GetShowResultsButton();
            if (showResultsButton != null)
                showResultsButton.IsEnabled = true;

            // Hide quick win buttons
            var quickWinA = GetQuickWinTeamA();
            var quickWinB = GetQuickWinTeamB();

            if (quickWinA != null) quickWinA.IsVisible = false;
            if (quickWinB != null) quickWinB.IsVisible = false;

            // Disable live matches tab
            var mainTabControl = this.FindControl<TabControl>("MainTabControl");
            if (mainTabControl != null && mainTabControl.ItemCount >= 4)
            {
                var liveMatchesTab = mainTabControl.Items[2] as TabItem;
                if (liveMatchesTab != null) liveMatchesTab.IsEnabled = false;

                // Switch to standings tab
                mainTabControl.SelectedIndex = 3;
            }
        }

        private void ShowResultsButton_Click(object sender, RoutedEventArgs e)
        {
            var resultsPanel = GetResultsPanel();
            var resultsDialogOverlay = GetResultsDialogOverlay();

            if (resultsPanel == null || resultsDialogOverlay == null)
                return;

            // Clear previous results
            resultsPanel.Children.Clear();

            // Add header
            resultsPanel.Children.Add(new TextBlock
            {
                Text = "MATCH RESULTS",
                FontSize = 18,
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Foreground = Avalonia.Media.Brush.Parse("#3498DB"),
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 15)
            });

            // Add all completed matches
            foreach (var fixture in Fixtures.Where(f => f.IsCompleted))
            {
                var resultCard = new Border
                {
                    Background = Avalonia.Media.Brush.Parse("#F8F9FA"),
                    CornerRadius = new CornerRadius(6),
                    BorderBrush = Avalonia.Media.Brush.Parse("#E0E0E0"),
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(15),
                    Margin = new Thickness(0, 0, 0, 10)
                };

                var grid = new Grid();
                grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
                grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
                grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));

                var teamAText = new TextBlock
                {
                    Text = $"{fixture.TeamA} ({fixture.ScoreA})",
                    FontWeight = fixture.ScoreA > fixture.ScoreB ?
                        Avalonia.Media.FontWeight.Bold : Avalonia.Media.FontWeight.Normal,
                    Foreground = fixture.ScoreA > fixture.ScoreB ?
                        Avalonia.Media.Brush.Parse("#27AE60") : Avalonia.Media.Brush.Parse("#2C3E50"),
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right,
                    Margin = new Thickness(0, 0, 10, 0)
                };

                var vsText = new TextBlock
                {
                    Text = "VS",
                    Foreground = Avalonia.Media.Brush.Parse("#7F8C8D"),
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
                };

                var teamBText = new TextBlock
                {
                    Text = $"{fixture.TeamB} ({fixture.ScoreB})",
                    FontWeight = fixture.ScoreB > fixture.ScoreA ?
                        Avalonia.Media.FontWeight.Bold : Avalonia.Media.FontWeight.Normal,
                    Foreground = fixture.ScoreB > fixture.ScoreA ?
                        Avalonia.Media.Brush.Parse("#27AE60") : Avalonia.Media.Brush.Parse("#2C3E50"),
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left,
                    Margin = new Thickness(10, 0, 0, 0)
                };

                grid.Children.Add(teamAText);
                Grid.SetColumn(teamAText, 0);
                grid.Children.Add(vsText);
                Grid.SetColumn(vsText, 1);
                grid.Children.Add(teamBText);
                Grid.SetColumn(teamBText, 2);

                resultCard.Child = grid;
                resultsPanel.Children.Add(resultCard);
            }

            // Add team scores summary
            resultsPanel.Children.Add(new TextBlock
            {
                Text = "TEAM SCORES",
                FontSize = 18,
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Foreground = Avalonia.Media.Brush.Parse("#3498DB"),
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                Margin = new Thickness(0, 20, 0, 15)
            });

            foreach (var teamScore in TeamScores.OrderByDescending(ts => ts.TotalScore))
            {
                var scoreCard = new Border
                {
                    Background = Avalonia.Media.Brush.Parse("#F8F9FA"),
                    CornerRadius = new CornerRadius(6),
                    BorderBrush = Avalonia.Media.Brush.Parse("#E0E0E0"),
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(15),
                    Margin = new Thickness(0, 0, 0, 5)
                };

                var grid = new Grid();
                grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
                grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
                grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));

                var teamNameText = new TextBlock
                {
                    Text = teamScore.TeamName,
                    FontWeight = Avalonia.Media.FontWeight.SemiBold,
                    Foreground = Avalonia.Media.Brush.Parse("#2C3E50"),
                    VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
                };
                grid.Children.Add(teamNameText);
                Grid.SetColumn(teamNameText, 0);

                var scoreText = new TextBlock
                {
                    Text = $"Score: {teamScore.TotalScore}",
                    Foreground = Avalonia.Media.Brush.Parse("#3498DB"),
                    FontWeight = Avalonia.Media.FontWeight.Bold,
                    Margin = new Thickness(20, 0, 10, 0),
                    VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
                };
                grid.Children.Add(scoreText);
                Grid.SetColumn(scoreText, 1);

                var recordText = new TextBlock
                {
                    Text = $"W:{teamScore.Wins} L:{teamScore.Losses}",
                    Foreground = Avalonia.Media.Brush.Parse("#7F8C8D"),
                    VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
                };
                grid.Children.Add(recordText);
                Grid.SetColumn(recordText, 2);

                scoreCard.Child = grid;
                resultsPanel.Children.Add(scoreCard);
            }

            // Show dialog
            resultsDialogOverlay.IsVisible = true;
        }

        private void CloseResultsDialog_Click(object sender, RoutedEventArgs e)
        {
            var resultsDialogOverlay = GetResultsDialogOverlay();
            if (resultsDialogOverlay != null)
                resultsDialogOverlay.IsVisible = false;
        }

        private void UpdateTabEnableStates()
        {
            var mainTabControl = this.FindControl<TabControl>("MainTabControl");
            if (mainTabControl != null && mainTabControl.ItemCount >= 2)
            {
                var fixturesTab = mainTabControl.Items[1] as TabItem;

                if (fixturesTab != null)
                    fixturesTab.IsEnabled = Teams.Count >= 2 && Players.Count >= 2;
            }
        }

        private void LoadSampleData()
        {
            // Sample teams
            Teams.Add(new Team { Id = 1, Name = "Dragons", PlayerCount = 2 });
            Teams.Add(new Team { Id = 2, Name = "Tigers", PlayerCount = 2 });
            Teams.Add(new Team { Id = 3, Name = "Sharks", PlayerCount = 2 });

            // Sample players
            Players.Add(new Player { Id = 1, Name = "John Smith", Team = "Dragons", TeamId = 1 });
            Players.Add(new Player { Id = 2, Name = "Mike Johnson", Team = "Dragons", TeamId = 1 });
            Players.Add(new Player { Id = 3, Name = "David Lee", Team = "Tigers", TeamId = 2 });
            Players.Add(new Player { Id = 4, Name = "Tom Brown", Team = "Tigers", TeamId = 2 });
            Players.Add(new Player { Id = 5, Name = "Chris Evans", Team = "Sharks", TeamId = 3 });
            Players.Add(new Player { Id = 6, Name = "James Wilson", Team = "Sharks", TeamId = 3 });

            UpdateTabEnableStates();
        }
    }

    // Model Classes
    public class Team
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int PlayerCount { get; set; }

        public override string ToString() => Name;
    }

    public class Player
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Team { get; set; }
        public int TeamId { get; set; }
    }

    public class Fixture
    {
        public int Id { get; set; }
        public string TeamA { get; set; }
        public string TeamB { get; set; }
        public List<Player> PlayersA { get; set; }
        public List<Player> PlayersB { get; set; }
        public int GamesPerMatch { get; set; }
        public int ScoreA { get; set; }
        public int ScoreB { get; set; }
        public bool IsCompleted { get; set; }
    }

    public class Match
    {
        public int Id { get; set; }
        public string TeamA { get; set; }
        public string TeamB { get; set; }
        public int ScoreA { get; set; }
        public int ScoreB { get; set; }
        public bool IsCompleted { get; set; }
    }

    public class Standing
    {
        public int Rank { get; set; }
        public string TeamName { get; set; }
        public int Wins { get; set; }
        public int Losses { get; set; }
        public int Points { get; set; }
        public int TotalScore { get; set; }
    }

    public class TeamScore
    {
        public string TeamName { get; set; }
        public int MatchesPlayed { get; set; }
        public int TotalScore { get; set; }
        public int Wins { get; set; }
        public int Losses { get; set; }
    }
}