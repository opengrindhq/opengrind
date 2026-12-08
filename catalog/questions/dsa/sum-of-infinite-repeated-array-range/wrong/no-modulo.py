def repeated_range_sums(nums: list[int], queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: the exact sum is returned without reducing it.
    n = len(nums)
    prefix = [0]
    for v in nums:
        prefix.append(prefix[-1] + v)
    copy_sum = prefix[n]

    def upto(x):
        copies, rem = divmod(x, n)
        return copies * copy_sum + prefix[rem]

    return [upto(r) - upto(l - 1) for l, r in queries]
