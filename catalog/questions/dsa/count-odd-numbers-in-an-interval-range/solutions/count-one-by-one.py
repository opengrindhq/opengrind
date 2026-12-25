def count_odds(low: int, high: int) -> int:
    count = 0
    for number in range(low, high + 1):
        if number % 2 == 1:
            count += 1
    return count
