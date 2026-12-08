def minimum_added_integer(nums1: list[int], nums2: list[int]) -> int:
    a = sorted(nums1)
    b = sorted(nums2)

    def lines_up(x: int) -> bool:
        # Both lists are in order, so one pass shows whether nums2 is left after the shift and the deletions.
        j = 0
        for v in a:
            if j < len(b) and v + x == b[j]:
                j += 1
        return j == len(b)

    # Two deletions leave the smallest survivor at one of the first three sorted positions.
    return min(b[0] - a[i] for i in range(3) if lines_up(b[0] - a[i]))
