def max_sum(nums: list[int], k: int, m: int) -> int:
    n = len(nums)
    NEG = -10**18
    pre = [0]
    for x in nums:
        pre.append(pre[-1] + x)
    # total[j][i]: the best total of exactly j subarrays inside the first i elements.
    total = [[0] * (n + 1)]
    for j in range(1, k + 1):
        total.append([NEG] * (n + 1))
        for i in range(j * m, n + 1):
            # The last subarray ends at element i and starts right after the first s elements.
            tries = []
            for s in range((j - 1) * m, i - m + 1):
                tries.append(total[j - 1][s] + pre[i] - pre[s])
            take = max(tries)
            skip = total[j][i - 1]
            total[j][i] = max(skip, take)
    return total[k][n]
