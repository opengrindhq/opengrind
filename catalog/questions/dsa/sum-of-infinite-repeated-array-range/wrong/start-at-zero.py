def repeated_range_sums(nums: list[int], queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: the leftover is read from the start of the array, not from the range's first position.
    M = 10**9 + 7
    n = len(nums)
    prefix = [0]
    for v in nums:
        prefix.append(prefix[-1] + v)
    copy_sum = prefix[n]
    out = []
    for l, r in queries:
        copies, rem = divmod(r - l + 1, n)
        out.append((copies * copy_sum + prefix[rem]) % M)
    return out
