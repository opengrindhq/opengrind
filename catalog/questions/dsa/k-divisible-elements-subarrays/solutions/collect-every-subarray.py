def count_distinct(nums, k, p):
    seen = set()
    for i in range(len(nums)):
        for j in range(i, len(nums)):
            part = nums[i:j + 1]
            if sum(1 for x in part if x % p == 0) <= k:
                seen.add(tuple(part))
    return len(seen)
