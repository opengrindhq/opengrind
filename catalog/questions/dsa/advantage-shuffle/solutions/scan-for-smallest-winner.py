def advantage_count(nums1, nums2):
    remaining = sorted(nums1)
    answer = [0] * len(nums2)
    for i in sorted(range(len(nums2)), key=lambda i: nums2[i]):
        beat = None
        for j, value in enumerate(remaining):
            if value > nums2[i]:
                beat = j
                break
        if beat is None:
            beat = 0
        answer[i] = remaining.pop(beat)
    return answer
