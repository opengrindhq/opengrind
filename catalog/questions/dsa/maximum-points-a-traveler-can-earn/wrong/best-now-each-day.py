def max_score(n: int, k: int, stay_score: list[list[int]], travel_score: list[list[int]]) -> int:
    # Wrong on purpose: each day takes whichever gains more right now, a stay or the best move, and never looks ahead.
    best = 0
    for start in range(n):
        city, total = start, 0
        for i in range(k):
            stay_gain = stay_score[i][city]
            options = [d for d in range(n) if d != city]
            if options:
                dest = max(options, key=lambda d: travel_score[city][d])
                if travel_score[city][dest] > stay_gain:
                    total += travel_score[city][dest]
                    city = dest
                    continue
            total += stay_gain
        best = max(best, total)
    return best
