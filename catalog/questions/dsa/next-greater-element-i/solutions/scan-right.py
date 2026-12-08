def next_greater_element(nums1: list[int], nums2: list[int]) -> list[int]:
    answer = []
    for value in nums1:
        place = nums2.index(value)
        found = -1
        for j in range(place + 1, len(nums2)):
            if nums2[j] > value:
                found = nums2[j]
                break
        answer.append(found)
    return answer
