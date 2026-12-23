def find_shortest_sub_array(nums):
    top = 0
    for x in set(nums):
        top = max(top, nums.count(x))
    best = len(nums)
    for value in set(nums):
        copies = nums.count(value)
        if copies == top:
            first = nums.index(value)
            last = len(nums) - 1
            while nums[last] != value:
                last -= 1
            length = last - first + 1
            best = min(best, length)
    return best
