def max_sum_of_three_subarrays(nums: list[int], k: int) -> list[int]:
    n = len(nums)
    prefix = [0]
    for x in nums:
        prefix.append(prefix[-1] + x)
    sums = [prefix[i + k] - prefix[i] for i in range(n - k + 1)]
    m = len(sums)
    best_total = -1
    answer = []
    for a in range(m - 2 * k):
        for b in range(a + k, m - k):
            for c in range(b + k, m):
                total = sums[a] + sums[b] + sums[c]
                if total > best_total:
                    best_total = total
                    answer = [a, b, c]
    return answer
