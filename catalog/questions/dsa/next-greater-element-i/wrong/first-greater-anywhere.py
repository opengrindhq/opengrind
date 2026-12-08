def next_greater_element(nums1, nums2):
    answer = []
    for value in nums1:
        found = -1
        for candidate in nums2:
            if candidate > value:
                found = candidate
                break
        answer.append(found)
    return answer
