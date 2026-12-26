def count_odds(low: int, high: int) -> int:
    # From 0 to high there are high + 1 numbers. Pair each even one with the odd one after it: one odd to a pair.
    up_to_high = (high + 1) // 2
    # From 0 to low - 1 there are low numbers. One left over is always even, so rounding down is safe.
    below_low = low // 2
    answer = up_to_high - below_low
    return answer
