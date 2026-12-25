def count_odds(low: int, high: int) -> int:
    # Wrong on purpose: halves high without adding 1 for the 0, so an odd high is lost.
    up_to_high = high // 2
    below_low = low // 2
    answer = up_to_high - below_low
    return answer
