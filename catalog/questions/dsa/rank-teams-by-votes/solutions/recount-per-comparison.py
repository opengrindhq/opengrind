from functools import cmp_to_key


def rank_teams(votes):
    teams = list(votes[0])
    size = len(teams)

    def tally(team):
        return [sum(1 for vote in votes if vote[p] == team) for p in range(size)]

    def compare(a, b):
        counts_a, counts_b = tally(a), tally(b)
        for x, y in zip(counts_a, counts_b):
            if x != y:
                return -1 if x > y else 1
        return -1 if a < b else 1

    return "".join(sorted(teams, key=cmp_to_key(compare)))
