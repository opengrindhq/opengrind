def max_sum_of_length_k(nums: list[int], k: int) -> int:
    if k > len(nums):
        return -1
    values = sorted(set(nums))
    m = len(values)
    rank = {v: i + 1 for i, v in enumerate(values)}

    def query(tree, i):
        best = None
        while i > 0:
            if tree[i] is not None and (best is None or tree[i] > best):
                best = tree[i]
            i -= i & -i
        return best

    def update(tree, i, val):
        while i <= m:
            if tree[i] is None or val > tree[i]:
                tree[i] = val
            i += i & -i

    # trees[l] answers: best sum of a length-l run seen so far ending at a value at most v.
    trees = [None] + [[None] * (m + 1) for _ in range(k)]
    for x in nums:
        r = rank[x]
        # Going down means this element never extends itself.
        for l in range(k, 0, -1):
            if l == 1:
                val = x
            else:
                prev = query(trees[l - 1], r)
                if prev is None:
                    continue
                val = prev + x
            update(trees[l], r, val)
    ans = query(trees[k], m)
    return -1 if ans is None else ans
