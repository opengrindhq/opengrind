def next_greater_element(nums1: list[int], nums2: list[int]) -> list[int]:
    answer = []
    next_greater = {}
    waiting = []  # values still looking for a larger one, largest at the bottom
    for value in nums2:
        while waiting and waiting[-1] < value:
            smaller = waiting.pop()
            next_greater[smaller] = value
        waiting.append(value)
    for asked in nums1:
        found = next_greater.get(asked, -1)
        answer.append(found)
    return answer
