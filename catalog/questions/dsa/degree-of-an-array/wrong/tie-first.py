def find_shortest_sub_array(nums):
    counts = {}
    for x in nums:
        counts[x] = counts.get(x, 0) + 1
    top = max(counts, key=counts.get)
    first = nums.index(top)
    last = len(nums) - 1 - nums[::-1].index(top)
    return last - first + 1
