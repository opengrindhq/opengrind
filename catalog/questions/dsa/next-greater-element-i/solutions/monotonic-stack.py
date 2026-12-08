def next_greater_element(nums1: list[int], nums2: list[int]) -> list[int]:
    next_greater = {}
    waiting = []  # values still looking for a bigger one, largest at the bottom
    for value in nums2:
        while waiting and waiting[-1] < value:
            next_greater[waiting.pop()] = value
        waiting.append(value)
    return [next_greater.get(value, -1) for value in nums1]
