from operator import add


def max_score(n: int, k: int, stay_score: list[list[int]], travel_score: list[list[int]]) -> int:
    # into[c][p]: the points for moving from p to c, so a column of travel_score is read at once.
    into = [[travel_score[p][c] for p in range(n)] for c in range(n)]
    best = [0] * n  # best[c]: most points so far, ending the day in city c
    for i in range(k):
        today = stay_score[i]
        # Arriving in c takes the best of last day's totals plus the move; staying adds today's stay score.
        # A move to the same city is worth 0, so it never beats staying, and it can be left in.
        best = [max(max(map(add, best, into[c])), best[c] + today[c]) for c in range(n)]
    return max(best)
