# Wrong on purpose: treats an equal earlier number as increasing.
def count_longest_increasing(nums):
    n = len(nums)
    length = [1] * n
    ways = [1] * n
    for i in range(n):
        for j in range(i):
            if nums[j] <= nums[i]:
                if length[j] + 1 > length[i]:
                    length[i] = length[j] + 1
                    ways[i] = ways[j]
                elif length[j] + 1 == length[i]:
                    ways[i] += ways[j]
    best = max(length)
    return sum(ways[i] for i in range(n) if length[i] == best)
