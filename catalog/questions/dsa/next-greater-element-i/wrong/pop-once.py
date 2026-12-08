def next_greater_element(nums1, nums2):
    next_greater = {}
    waiting = []
    for value in nums2:
        if waiting and waiting[-1] < value:
            next_greater[waiting.pop()] = value
        waiting.append(value)
    return [next_greater.get(value, -1) for value in nums1]
