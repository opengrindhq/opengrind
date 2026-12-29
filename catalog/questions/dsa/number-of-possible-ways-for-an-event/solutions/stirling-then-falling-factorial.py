MOD = 10**9 + 7


def number_of_ways(n: int, x: int, y: int) -> int:
    # stirling[k]: ways to split the performers so far into exactly k non-empty bands.
    stirling = [0] * (n + 1)
    stirling[0] = 1
    for i in range(1, n + 1):
        # Descending k keeps stirling[k - 1] at its value from before this performer.
        for k in range(i, 0, -1):
            same = stirling[k]  # already k bands: join any one of them
            fewer = stirling[k - 1]  # one band short: start a new one
            joined = same * k
            splits = (joined + fewer) % MOD
            stirling[k] = splits
        stirling[0] = 0

    total = 0
    arrangements = 1  # x * (x - 1) * ... : give each band its own stage, in order
    scores = 1  # y to the power bands
    for bands in range(1, min(n, x) + 1):
        free = x - bands + 1  # stages the earlier bands left
        arrangements = arrangements * free % MOD
        scores = scores * y % MOD
        events = stirling[bands] * arrangements % MOD * scores % MOD
        total = (total + events) % MOD
    return total
