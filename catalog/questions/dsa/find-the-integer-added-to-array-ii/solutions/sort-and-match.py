def minimum_added_integer(nums1: list[int], nums2: list[int]) -> int:
    a = sorted(nums1)
    b = sorted(nums2)
    best = float("inf")
    # Two deletions leave the smallest survivor at one of the first three sorted positions.
    for i in range(3):
        x = b[0] - a[i]
        if x >= best:
            continue
        # Both lists are in order, so one pass matches what it can and skips the deleted values.
        j = 0
        for k in range(len(a)):
            moved = a[k] + x
            if j < len(b) and moved == b[j]:
                j += 1
        if j == len(b):
            best = x
    return best
