MOD = 998244353


def count_sequences(length: int, values: int, changes: int) -> int:
    later = length - 1
    if changes > later:
        return 0
    top = 1
    bottom = 1
    for i in range(changes):
        free = later - i  # positions the next change can still go to
        top = top * free % MOD
        repeats = i + 1
        bottom = bottom * repeats % MOD
    # Dividing by bottom, done as a multiplication because these are remainders.
    chosen = top * pow(bottom, MOD - 2, MOD) % MOD
    fills = values * pow(values - 1, changes, MOD) % MOD
    total = chosen * fills % MOD
    return total
