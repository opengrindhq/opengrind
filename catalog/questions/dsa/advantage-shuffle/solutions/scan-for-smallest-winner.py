def advantage_count(nums1, nums2):
    remaining = sorted(nums1)
    answer = [0] * len(nums2)
    # Positions from the weakest opponent up.
    for i in sorted(range(len(nums2)), key=lambda i: nums2[i]):
        # When no number left can win, the smallest is spent.
        beat = 0
        for j, value in enumerate(remaining):
            if value > nums2[i]:
                beat = j
                break
        answer[i] = remaining.pop(beat)
    return answer
