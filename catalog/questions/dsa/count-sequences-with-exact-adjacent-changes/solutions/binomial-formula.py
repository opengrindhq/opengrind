MOD = 998244353


def count_sequences(length: int, values: int, changes: int) -> int:
    later = length - 1
    if changes > later:
        return 0
    top = 1
    bottom = 1
    for i in range(changes):
        top = top * (later - i) % MOD
        bottom = bottom * (i + 1) % MOD
    chosen = top * pow(bottom, MOD - 2, MOD) % MOD
    return chosen * (values % MOD) % MOD * pow(values - 1, changes, MOD) % MOD
