import itertools


def smallest_xor_sum(nums1: list[int], nums2: list[int]) -> int:
    # Try every rearrangement of nums2 and keep the smallest XOR sum.
    return min(sum(a ^ b for a, b in zip(nums1, order)) for order in itertools.permutations(nums2))
