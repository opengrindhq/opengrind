def most_frequent_even(nums: list[int]) -> int:
    sorted_nums = sorted(nums)
    best_val = -1
    best_count = 0
    i = 0
    n = len(sorted_nums)
    while i < n:
        if sorted_nums[i] % 2 != 0:
            i += 1
            continue
        j = i
        while j < n and sorted_nums[j] == sorted_nums[i]:
            j += 1
        count = j - i
        if count > best_count:
            best_count = count
            best_val = sorted_nums[i]
        i = j
    return best_val
