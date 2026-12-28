def find_subarray(arr: list[int]) -> list[int]:
    n = len(arr)
    lo, lowest = 0, arr[0]  # earlier index with the smallest value minus index
    hi, highest = 0, arr[0]  # earlier index with the largest value plus index
    for j in range(1, n):
        minus = arr[j] - j
        plus = arr[j] + j
        # arr[j] - arr[lo] > j - lo + 1 says the same as rise >= 2
        rise = minus - lowest
        fall = highest - plus
        if rise >= 2:
            return [lo + 1, j + 1]
        if fall >= 2:
            return [hi + 1, j + 1]
        if minus < lowest:
            lo, lowest = j, minus
        if plus > highest:
            hi, highest = j, plus
    return [-1, -1]
