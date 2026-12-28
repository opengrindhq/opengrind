def can_split_after_removal(nums: list[int]) -> bool:
    n = len(nums)
    pre = [0] * (n + 1)  # pre[s]: the sum of the first s values
    for i in range(n):
        pre[i + 1] = pre[i] + nums[i]
    total = pre[n]
    # A cut at s has s values of nums on its left.
    first, last = {}, {}
    for s in range(1, n - 1):
        first.setdefault(pre[s], s)
    for c in range(2, n):
        last[pre[c]] = c
    for r in range(n):
        x = nums[r]
        rest = total - x
        odd = rest % 2 != 0
        if odd:
            continue
        half = rest // 2
        with_x = half + x  # the running total at a cut after x still counts x
        late = last.get(with_x, 0)  # 0: no such cut
        early = first.get(half, n)  # n: no such cut
        if late > r or early <= r:
            return True
    return False
