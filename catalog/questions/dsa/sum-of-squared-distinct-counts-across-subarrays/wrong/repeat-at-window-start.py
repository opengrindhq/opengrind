def sum_counts(nums: list[int]) -> int:
    # Wrong on purpose: an element is new in a window when its previous copy is before the window, which needs
    # "<". With "<=", a copy whose earlier twin sits at the window's first position is counted as new too.
    n = len(nums)
    prev = [-1] * n
    last = {}
    for i, value in enumerate(nums):
        prev[i] = last.get(value, -1)
        last[value] = i
    total = 0
    for l in range(n):
        for r in range(l, n):
            distinct = sum(1 for i in range(l, r + 1) if prev[i] <= l)
            total += distinct * distinct
    return total % (10 ** 9 + 7)
