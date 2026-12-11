using System.Collections.ObjectModel;
using System.Text.Json;
namespace QuestLog;

public partial class MainPage : ContentPage
{
    public ObservableCollection<Quest> Quests { get; } = new();
    string path = Path.Combine(FileSystem.AppDataDirectory, "quests.json");
    public MainPage()
    {
        InitializeComponent();
        BindingContext = this;
        Load();
        CountLabel.Text = $"{Quests.Count} quests";
    }
    private async void OnAddClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleEntry.Text))
        {
            await DisplayAlert("Error", "Enter a title", "OK");
            return;
        }
        int reward;
        if (!int.TryParse(RewardEntry.Text, out reward) || reward < 0)
        {
            await DisplayAlert("Error", "Enter a valid reward", "OK");
            return;
        }
        Quest quest = new Quest();
        quest.Title = TitleEntry.Text;
        quest.Giver = GiverEntry.Text ?? "";
        quest.Reward = reward;
        Quests.Add(quest);
        CountLabel.Text = $"{Quests.Count} quests";
        TitleEntry.Text = "";
        GiverEntry.Text = "";
        RewardEntry.Text = "";
        Save();
    }
    private void OnRemoveClicked(object sender, EventArgs e)
    {
        Quest quest = QuestView.SelectedItem as Quest;
        if (quest == null) return;
        Quests.Remove(quest);
        CountLabel.Text = $"{Quests.Count} quests";
        Save();
    }
    void Save()
    {
        string json = JsonSerializer.Serialize(Quests);
        File.WriteAllText(path, json);
    }
    void Load()
    {
        if (!File.Exists(path)) return;
        string json = File.ReadAllText(path);
        List<Quest> saved = JsonSerializer.Deserialize<List<Quest>>(json);
        if (saved == null) return;
        foreach (Quest quest in saved)
        {
            Quests.Add(quest);
        }
    }
}