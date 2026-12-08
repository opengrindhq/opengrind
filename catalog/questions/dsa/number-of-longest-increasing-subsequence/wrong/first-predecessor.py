# Wrong on purpose: an equal-length tie keeps only the count already held, so a second valid predecessor is lost.
def count_longest_increasing(nums):
    n = len(nums)
    length = [1] * n
    ways = [1] * n
    for i in range(n):
        for j in range(i):
            if nums[j] < nums[i] and length[j] + 1 > length[i]:
                length[i] = length[j] + 1
                ways[i] = ways[j]
    best = max(length)
    return sum(ways[i] for i in range(n) if length[i] == best)
