from bisect import bisect_right


def maximum_sum_queries(nums1, nums2, queries):
    # Wrong on purpose: the second threshold is never checked, so only the first one decides which pairs count.
    by_first = sorted(range(len(nums1)), key=lambda j: -nums1[j])
    negated = [-nums1[j] for j in by_first]
    best_so_far = []
    best = -1
    for j in by_first:
        best = max(best, nums1[j] + nums2[j])
        best_so_far.append(best)
    answer = []
    for x, y in queries:
        k = bisect_right(negated, -x)
        answer.append(best_so_far[k - 1] if k else -1)
    return answer
