def advantage_count(nums1, nums2):
    remaining = sorted(nums1)
    answer = [0] * len(nums2)
    for i in range(len(nums2)):
        if remaining[-1] > nums2[i]:
            answer[i] = remaining.pop()
        else:
            answer[i] = remaining.pop(0)
    return answer
