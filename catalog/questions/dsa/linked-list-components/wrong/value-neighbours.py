def num_components(head, nums):
    # Wrong on purpose: joins values that are next to each other in number, and ignores the list order.
    wanted = set(nums)
    components = 0
    for value in nums:
        if value - 1 not in wanted:
            components += 1
    return components
