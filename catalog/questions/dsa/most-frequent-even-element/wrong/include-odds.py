def most_frequent_even(nums: list[int]) -> int:
    # Wrong: finds overall mode, then checks if it is even
    counts = {}
    for x in nums:
        counts[x] = counts.get(x, 0) + 1
    best_val = -1
    best_count = -1
    for val in sorted(counts.keys()):
        if counts[val] > best_count:
            best_count = counts[val]
            best_val = val
    return best_val if best_val % 2 == 0 else -1
