def min_expected_time(probs: list[float]) -> float:
    n = len(probs)
    p = sorted(probs, reverse=True)
    # rest[j] is the probability of the symbols j, j+1, ... that have no code yet.
    rest = [sum(p[j:]) for j in range(n + 1)]
    dead = float('inf')  # no way to finish from here
    memo = {}

    def solve(done, a, b):
        # done symbols have codes, a positions are free now, b become free one unit later.
        if a + b == 0:
            return 0.0 if done == n else dead
        if (done, a, b) not in memo:
            best = dead
            room = n - done - a - b  # each split adds one position, and n is enough
            for k in range(min(a, room) + 1):
                # k positions split into an A child and a B child; the other a - k become symbols.
                finished = done + a - k
                waiting = rest[finished]  # everyone unfinished pays for the next unit
                later = b + k
                after = solve(finished, later, k)
                if waiting + after < best:
                    best, splits = waiting + after, k
            memo[done, a, b] = best
        return memo[done, a, b]

    return round(solve(0, 1, 0), 5)
