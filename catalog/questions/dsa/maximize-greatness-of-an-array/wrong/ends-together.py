def maximize_greatness(nums: list[int]) -> int:
    # Wrong on purpose: the largest value is always spent on the smallest waiting value.
    a = sorted(nums)
    low, high = 0, len(a) - 1
    wins = 0
    while low < high:
        if a[high] > a[low]:
            wins += 1
            low += 1
        high -= 1
    return wins
