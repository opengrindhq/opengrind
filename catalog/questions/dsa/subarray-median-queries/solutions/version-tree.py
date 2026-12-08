def subarray_medians(arr: list[int], starts: list[int], ends: list[int]) -> list[int]:
    values = sorted(set(arr))
    rank = {v: i for i, v in enumerate(values)}
    top = len(values) - 1
    # Node 0 is the empty tree; each insert adds one path of nodes.
    left = [0]
    right = [0]
    count = [0]

    def insert(prev: int, lo: int, hi: int, pos: int) -> int:
        node = len(count)
        left.append(left[prev])
        right.append(right[prev])
        count.append(count[prev] + 1)
        if lo < hi:
            mid = (lo + hi) // 2
            if pos <= mid:
                left[node] = insert(left[prev], lo, mid, pos)
            else:
                right[node] = insert(right[prev], mid + 1, hi, pos)
        return node

    roots = [0]
    for v in arr:
        roots.append(insert(roots[-1], 0, top, rank[v]))

    answers = []
    for start, end in zip(starts, ends):
        a, b = roots[start - 1], roots[end]
        length = end - start + 1
        k = (length + 1) // 2
        lo, hi = 0, top
        while lo < hi:
            mid = (lo + hi) // 2
            in_left = count[left[b]] - count[left[a]]
            if k <= in_left:
                a, b = left[a], left[b]
                hi = mid
            else:
                k -= in_left
                a, b = right[a], right[b]
                lo = mid + 1
        answers.append(values[lo])
    return answers
