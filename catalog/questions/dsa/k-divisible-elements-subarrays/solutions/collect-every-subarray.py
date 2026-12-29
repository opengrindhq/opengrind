def count_distinct(nums, k, p):
    seen = set()
    for start in range(len(nums)):
        for end in range(start, len(nums)):
            part = tuple(nums[start:end + 1])
            divisible = 0
            for x in part:
                if x % p == 0:
                    divisible += 1
            if divisible <= k:
                seen.add(part)
    return len(seen)
