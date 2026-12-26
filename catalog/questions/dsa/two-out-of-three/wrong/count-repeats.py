def two_out_of_three(nums1: list[int], nums2: list[int], nums3: list[int]) -> list[int]:
    # Wrong on purpose: every copy adds a vote, so two copies inside one list are enough on their own.
    tally: dict[int, int] = {}
    for lst in (nums1, nums2, nums3):
        for x in lst:
            tally[x] = tally.get(x, 0) + 1
    return [x for x, votes in tally.items() if votes >= 2]
