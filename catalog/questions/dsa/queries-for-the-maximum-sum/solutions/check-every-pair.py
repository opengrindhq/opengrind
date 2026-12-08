def maximum_sum_queries(nums1: list[int], nums2: list[int], queries: list[list[int]]) -> list[int]:
    answer = []
    for x, y in queries:
        best = -1
        for a, b in zip(nums1, nums2):
            if a >= x and b >= y and a + b > best:
                best = a + b
        answer.append(best)
    return answer
