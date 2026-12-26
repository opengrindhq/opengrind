from functools import cmp_to_key


def rank_teams(votes: list[str]) -> str:
    teams = votes[0]
    size = len(teams)

    def tally(team):
        return [sum(1 for vote in votes if vote[place] == team) for place in range(size)]

    def compare(a, b):
        counts_a, counts_b = tally(a), tally(b)
        ahead = min(a, b)  # the alphabet, unless some place decides
        for place in range(size):
            if counts_a[place] != counts_b[place]:
                ahead = a if counts_a[place] > counts_b[place] else b
                break
        a_first = ahead == a
        return -1 if a_first else 1

    ranked = sorted(teams, key=cmp_to_key(compare))
    return "".join(ranked)
