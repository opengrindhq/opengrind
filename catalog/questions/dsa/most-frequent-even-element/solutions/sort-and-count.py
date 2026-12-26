def most_frequent_even(nums: list[int]) -> int:
    sorted_nums = sorted(nums)
    best_val = -1
    best_count = 0
    i = 0
    n = len(sorted_nums)
    while i < n:
        val = sorted_nums[i]
        if val % 2 != 0:
            i += 1
            continue
        j = i
        while j < n and sorted_nums[j] == val:
            j += 1
        count = j - i
        if count > best_count:
            best_count = count
            best_val = val
        i = j
    return best_val
