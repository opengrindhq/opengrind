def count_hill_valley(nums: list[int]) -> int:
    # Merge each run of equal values into one entry, so every neighbour is a different value.
    runs = []
    for value in nums:
        if not runs or runs[-1] != value:
            runs.append(value)
    count = 0
    for i in range(1, len(runs) - 1):
        left, middle, right = runs[i - 1], runs[i], runs[i + 1]
        if (middle > left and middle > right) or (middle < left and middle < right):
            count += 1
    return count
