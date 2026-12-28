def can_split_after_removal(nums: list[int]) -> bool:
    # Wrong on purpose: when several cuts share a running total, only the first of them is kept, for both sides.
    n = len(nums)
    pre = [0] * (n + 1)
    for i in range(n):
        pre[i + 1] = pre[i] + nums[i]
    total = pre[n]
    before, after = {}, {}
    for s in range(1, n - 1):
        before.setdefault(pre[s], s)
    for c in range(2, n):
        after.setdefault(pre[c], c)
    for r in range(n):
        x = nums[r]
        rest = total - x
        odd = rest % 2 != 0
        if odd:
            continue
        half = rest // 2
        with_x = half + x
        late = after.get(with_x, 0)
        early = before.get(half, n)
        if late > r or early <= r:
            return True
    return False
