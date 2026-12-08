def three_consecutive_odds(arr):
    for i in range(0, len(arr) - 2, 2):
        if arr[i] % 2 and arr[i + 1] % 2 and arr[i + 2] % 2:
            return True
    return False
