from bisect import bisect_left, bisect_right


def kth_smallest_product(nums1: list[int], nums2: list[int], k: int) -> int:
    m = len(nums2)
    # The smallest product always comes from two numbers at the ends of their lists.
    value = min(nums1[0] * nums2[0], nums1[0] * nums2[-1], nums1[-1] * nums2[0], nums1[-1] * nums2[-1])
    while True:
        at_most = 0
        for x in nums1:
            if x > 0:
                # x * y <= value exactly when y <= value // x
                at_most += bisect_right(nums2, value // x)
            elif x < 0:
                # x * y <= value exactly when y >= value / x, which rounds up
                at_most += m - bisect_left(nums2, -((-value) // x))
            elif value >= 0:
                at_most += m
        if at_most >= k:
            return value
        value += 1
