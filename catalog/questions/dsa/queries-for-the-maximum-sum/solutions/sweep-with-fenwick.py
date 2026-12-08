from bisect import bisect_left


def maximum_sum_queries(nums1: list[int], nums2: list[int], queries: list[list[int]]) -> list[int]:
    ys = sorted(set(nums2))
    m = len(ys)
    # Fenwick layout over reversed ranks: a prefix of positions covers every second value at or above a threshold.
    tree = [-1] * (m + 1)
    by_first = sorted(range(len(nums1)), key=lambda j: -nums1[j])
    order = sorted(range(len(queries)), key=lambda i: -queries[i][0])
    answer = [-1] * len(queries)
    p = 0
    for i in order:
        x, y = queries[i]
        while p < len(by_first) and nums1[by_first[p]] >= x:
            j = by_first[p]
            p += 1
            value = nums1[j] + nums2[j]
            pos = m - bisect_left(ys, nums2[j])
            while pos <= m:
                if tree[pos] < value:
                    tree[pos] = value
                pos += pos & -pos
        best = -1
        pos = m - bisect_left(ys, y)
        while pos > 0:
            if tree[pos] > best:
                best = tree[pos]
            pos -= pos & -pos
        answer[i] = best
    return answer
