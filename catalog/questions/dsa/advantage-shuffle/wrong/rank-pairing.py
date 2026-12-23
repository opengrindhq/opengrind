def advantage_count(nums1, nums2):
    ranked = sorted(nums1)
    opponents = sorted(nums2)
    order = sorted(range(len(nums2)), key=lambda i: nums2[i])
    answer = [0] * len(nums2)
    for k, i in enumerate(order):
        answer[i] = ranked[k]
    return answer
