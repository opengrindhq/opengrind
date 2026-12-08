def rank_teams(votes):
    teams = votes[0]
    firsts = {team: 0 for team in teams}
    for vote in votes:
        firsts[vote[0]] += 1
    return "".join(sorted(teams, key=lambda team: (-firsts[team], team)))
