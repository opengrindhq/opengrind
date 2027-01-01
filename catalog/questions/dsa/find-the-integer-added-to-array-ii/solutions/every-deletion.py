def minimum_added_integer(nums1: list[int], nums2: list[int]) -> int:
    a = sorted(nums1)
    b = sorted(nums2)
    best = float("inf")
    for i in range(len(a) - 1):
        for j in range(i + 1, len(a)):
            # Delete positions i and j. The smallest value left must land on the smallest of nums2.
            kept = a[:i] + a[i + 1:j] + a[j + 1:]
            x = b[0] - kept[0]
            moved = [v + x for v in kept]
            if moved == b:
                best = min(best, x)
    return best
