def find_minimum_time(strength: list[int], k: int) -> int:
    n = len(strength)
    broken = [False] * n
    order = [0] * n       # order[i]: the strength of the lock broken after i others
    factors = [0] * n     # factors[i]: the sword's factor for that lock
    minutes = [0] * n     # minutes[i]: the minutes that lock takes
    sums = [0] * (n + 1)  # sums[i]: the minutes spent on the first i locks
    best = [float("inf")]

    def break_next(i: int) -> None:
        if i == n:
            total = sums[n]
            least = min(best[0], total)
            best[0] = least
            return
        factor = 1 + i * k
        for j in range(n):
            if not broken[j]:
                broken[j] = True
                order[i] = strength[j]
                factors[i] = factor
                minutes[i] = -(-strength[j] // factor)  # rounded up
                sums[i + 1] = sums[i] + minutes[i]
                break_next(i + 1)
                broken[j] = False

    break_next(0)
    return best[0]
