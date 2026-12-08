def find_intersection_values(nums1: list[int], nums2: list[int]) -> list[int]:
    # Wrong on purpose: counts each shared value once, not each position.
    shared = set(nums1) & set(nums2)
    return [len(shared), len(shared)]
