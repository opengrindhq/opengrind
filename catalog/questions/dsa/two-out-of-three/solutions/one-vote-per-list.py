def two_out_of_three(nums1: list[int], nums2: list[int], nums3: list[int]) -> list[int]:
    tally: dict[int, int] = {}
    for lst in (nums1, nums2, nums3):
        distinct = set(lst)
        for x in distinct:
            tally[x] = tally.get(x, 0) + 1
    return [x for x, votes in tally.items() if votes >= 2]
