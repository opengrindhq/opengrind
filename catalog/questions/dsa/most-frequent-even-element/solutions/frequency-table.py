def most_frequent_even(nums: list[int]) -> int:
    counts = {}
    for x in nums:
        if x % 2 == 0:
            counts[x] = counts.get(x, 0) + 1
    if not counts:
        return -1
    best_val = -1
    best_count = -1
    for val, count in counts.items():
        if count > best_count or (count == best_count and val < best_val):
            best_count = count
            best_val = val
    return best_val
