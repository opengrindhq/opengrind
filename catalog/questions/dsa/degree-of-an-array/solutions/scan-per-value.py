def find_shortest_sub_array(nums):
    best = len(nums)
    top = 0
    for x in set(nums):
        top = max(top, nums.count(x))
    for x in set(nums):
        if nums.count(x) == top:
            first = nums.index(x)
            last = len(nums) - 1 - nums[::-1].index(x)
            best = min(best, last - first + 1)
    return best
