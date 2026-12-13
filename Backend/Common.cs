namespace Backend;


record Stop(string Id, string Name);

record Info(InfoItem[] Actual);

record InfoItem(
    int ActualRelativeTime,
    string ActualTime,
    string Direction,
    string PatternText,
    string PlannedTime
);

record AddStopsResult(IReadOnlyCollection<Stop> Added, IReadOnlyCollection<Stop> Updated);