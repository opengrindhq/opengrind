def min_operations(nums1: list[int], nums2: list[int]) -> int:
    if sum(nums1) > sum(nums2):
        nums1, nums2 = nums2, nums1
    # nums1 now has the smaller sum and will grow; nums2 will shrink.
    gap = sum(nums2) - sum(nums1)
    # rooms[i] is the most of the gap that changing value i can close.
    rooms = [6 - x for x in nums1] + [x - 1 for x in nums2]
    ops = 0
    while gap > 0:
        pick = 0
        for i in range(len(rooms)):
            if rooms[i] > rooms[pick]:
                pick = i
        room = rooms[pick]
        if room == 0:
            return -1
        rooms[pick] = 0
        move = min(room, gap)
        gap -= move
        ops += 1
    return ops
