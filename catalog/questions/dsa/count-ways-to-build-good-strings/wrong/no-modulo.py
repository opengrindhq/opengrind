def count_good_strings(low: int, high: int, zero: int, one: int) -> int:
    # Wrong on purpose: keeps the counts exact and never reduces them modulo 10^9 + 7.
    ways = [0] * (high + 1)
    ways[0] = 1
    for length in range(1, high + 1):
        if length >= zero:
            ways[length] += ways[length - zero]
        if length >= one:
            ways[length] += ways[length - one]
    return sum(ways[low:high + 1])
