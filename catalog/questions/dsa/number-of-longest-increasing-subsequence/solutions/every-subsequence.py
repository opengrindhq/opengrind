def count_longest_increasing(nums):
    n = len(nums)
    best = 0
    count = 0
    for mask in range(1, 1 << n):
        picked = [nums[i] for i in range(n) if mask >> i & 1]
        if all(picked[i] < picked[i + 1] for i in range(len(picked) - 1)):
            if len(picked) > best:
                best, count = len(picked), 1
            elif len(picked) == best:
                count += 1
    return count
