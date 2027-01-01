MOD = 998244353


def count_sequences(length: int, values: int, changes: int) -> int:
    if changes > length - 1:
        return 0
    others = values - 1  # the values a changed element can take
    # counts[used] = sequences up to this position with exactly `used` changes.
    counts = [values % MOD] + [0] * changes
    for position in range(1, length):
        following = [0] * (changes + 1)
        for used in range(changes + 1):
            same = counts[used]  # repeat the last value
            before = counts[used - 1] if used > 0 else 0
            switched = before * others % MOD  # change to another value
            ways = (same + switched) % MOD
            following[used] = ways
        counts = following
    return counts[changes]
