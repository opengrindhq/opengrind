def rank_teams(votes: list[str]) -> str:
    teams = votes[0]
    counts = {team: [0] * len(teams) for team in teams}
    for vote in votes:
        for place, team in enumerate(vote):
            counts[team][place] += 1

    def key(team):
        negated = tuple(-count for count in counts[team])  # more votes, smaller number
        sort_key = (negated, team)  # the letter breaks a full tie
        return sort_key

    ranked = sorted(teams, key=key)
    return "".join(ranked)
