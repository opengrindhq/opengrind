def max_score(nums1: list[int], nums2: list[int], k: int) -> int:
    # Wrong on purpose: take the k largest nums1 values, then multiply their sum by the smallest nums2 among them.
    chosen = sorted(range(len(nums1)), key=lambda i: nums1[i], reverse=True)[:k]
    return sum(nums1[i] for i in chosen) * min(nums2[i] for i in chosen)
