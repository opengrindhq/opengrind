def count_odds(low: int, high: int) -> int:
    # Wrong on purpose: pairs the numbers from low, so when both ends are odd the one left over is odd and is lost.
    length = high - low + 1
    answer = length // 2
    return answer
