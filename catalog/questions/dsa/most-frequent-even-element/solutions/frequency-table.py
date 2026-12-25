def most_frequent_even(nums: list[int]) -> int:
    counts = {}
    for x in nums:
        remainder = x % 2
        if remainder == 0:
            count = counts.get(x, 0) + 1
            counts[x] = count
    if not counts:
        return -1
    best_val = -1
    best_count = -1
    for val, count in counts.items():
        if count > best_count or (count == best_count and val < best_val):
            best_count = count
            best_val = val
    return best_val
