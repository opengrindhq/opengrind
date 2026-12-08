def max_dot_product(nums1: list[int], nums2: list[int]) -> int:
    n, m = len(nums1), len(nums2)
    chain = [[0] * m for _ in range(n)]  # best score of a chain whose last pair is (i, j)
    best = None
    for i in range(n):
        for j in range(m):
            before = 0  # starting fresh is always allowed
            for p in range(i):
                for q in range(j):
                    before = max(before, chain[p][q])
            chain[i][j] = nums1[i] * nums2[j] + before
            if best is None or chain[i][j] > best:
                best = chain[i][j]
    return best
