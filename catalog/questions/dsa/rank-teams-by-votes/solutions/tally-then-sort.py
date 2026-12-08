def rank_teams(votes):
    teams = votes[0]
    counts = {team: [0] * len(teams) for team in teams}
    for vote in votes:
        for position, team in enumerate(vote):
            counts[team][position] += 1
    return "".join(sorted(teams, key=lambda team: (tuple(-c for c in counts[team]), team)))
