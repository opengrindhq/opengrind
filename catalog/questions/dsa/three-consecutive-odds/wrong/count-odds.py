def three_consecutive_odds(arr):
    return sum(1 for x in arr if x % 2 == 1) >= 3
