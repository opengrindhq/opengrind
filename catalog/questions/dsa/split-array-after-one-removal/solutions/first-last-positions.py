def can_split_after_removal(nums: list[int]) -> bool:
    n = len(nums)
    pre = [0] * (n + 1)
    for i in range(n):
        pre[i + 1] = pre[i] + nums[i]
    total = pre[n]
    first, last = {}, {}
    for s in range(1, n - 1):
        first.setdefault(pre[s], s)
    for s in range(2, n):
        last[pre[s]] = s
    for r in range(n):
        x = nums[r]
        if (total + x) % 2 == 0 and (total + x) // 2 in last and last[(total + x) // 2] > r:
            return True
        if (total - x) % 2 == 0 and (total - x) // 2 in first and first[(total - x) // 2] <= r:
            return True
    return False
