from bisect import bisect_left


def maximum_sum_queries(nums1: list[int], nums2: list[int], queries: list[list[int]]) -> list[int]:
    ys = sorted(set(nums2))
    m = len(ys)
    # Fenwick tree over places: the highest second value has place 1, so a threshold keeps places 1 to last.
    tree = [-1] * (m + 1)
    by_first = sorted(range(len(nums1)), key=lambda j: -nums1[j])
    order = sorted(range(len(queries)), key=lambda i: -queries[i][0])
    p, answer = 0, [-1] * len(queries)
    for i in order:
        x, y = queries[i]
        while p < len(by_first) and nums1[by_first[p]] >= x:
            j = by_first[p]
            value = nums1[j] + nums2[j]
            place = m - bisect_left(ys, nums2[j])
            pos = place
            while pos <= m:
                if tree[pos] < value:
                    tree[pos] = value
                pos += pos & -pos
            p += 1
        best = -1
        last = m - bisect_left(ys, y)
        pos = last
        while pos > 0:
            if tree[pos] > best:
                best = tree[pos]
            pos -= pos & -pos
        answer[i] = best
    return answer
