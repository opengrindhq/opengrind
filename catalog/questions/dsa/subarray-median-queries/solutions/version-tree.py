def subarray_medians(arr: list[int], starts: list[int], ends: list[int]) -> list[int]:
    values = sorted(set(arr))
    rank = {v: i for i, v in enumerate(values)}
    top = len(values) - 1
    # Node 0 is the empty tree: it is its own left and right child.
    left = [0]
    right = [0]
    count = [0]

    # Each value makes new nodes for the ranges that hold it, and links to old nodes for the rest.
    roots = [0]
    for v in arr:
        pos = rank[v]
        old, low, high = roots[-1], 0, top
        roots.append(len(count))
        while True:
            left.append(left[old])
            right.append(right[old])
            count.append(count[old] + 1)
            if low == high:
                break
            middle = (low + high) // 2
            if pos <= middle:
                left[-1] = len(count)  # the node the next pass makes
                old, high = left[old], middle
            else:
                right[-1] = len(count)
                old, low = right[old], middle + 1

    answers = []
    for start, end in zip(starts, ends):
        before, upto = roots[start - 1], roots[end]
        length = end - start + 1
        k = (length + 1) // 2
        lo, hi = 0, top
        while lo < hi:
            mid = (lo + hi) // 2
            upto_end = count[left[upto]]
            before_start = count[left[before]]
            in_left = upto_end - before_start
            if k <= in_left:
                before, upto = left[before], left[upto]
                hi = mid
            else:
                k -= in_left
                before, upto = right[before], right[upto]
                lo = mid + 1
        answers.append(values[lo])
    return answers
