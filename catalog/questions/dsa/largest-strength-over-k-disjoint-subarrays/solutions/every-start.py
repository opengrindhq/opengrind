def maximum_strength(nums: list[int], k: int) -> int:
    NEG = float("-inf")
    n = len(nums)
    # best[j][m]: the best strength of j subarrays chosen from the first m elements.
    best = [[NEG] * (n + 1) for _ in range(k + 1)]
    best[0] = [0] * (n + 1)
    # totals[j][s]: the best total when subarray j starts at s and runs up to the current element.
    totals = [[NEG] * n for _ in range(k + 1)]
    for i in range(n):
        x = nums[i]
        for j in range(1, min(k, i + 1) + 1):
            weight = k - j + 1 if j % 2 == 1 else -(k - j + 1)
            push = weight * x
            before = best[j - 1][i]  # the j - 1 subarrays before this one, all ended before x
            totals[j][i] = before + push
            first = i
            for start in range(j - 1, i):
                totals[j][start] += push
                if totals[j][start] > totals[j][first]:
                    first = start
            ending_here = totals[j][first]
            leave_out = best[j][i]
            best[j][i + 1] = max(leave_out, ending_here)
    return best[k][n]
