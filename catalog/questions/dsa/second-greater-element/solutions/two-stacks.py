def second_greater_element(nums: list[int]) -> list[int]:
    answer = [-1] * len(nums)
    waiting_first = []   # positions still waiting for a first larger value, values non-increasing
    waiting_second = []  # positions that have one larger value so far, values non-increasing
    for i, x in enumerate(nums):
        # Positions in waiting_second that x exceeds have found their second larger value.
        while waiting_second and nums[waiting_second[-1]] < x:
            answer[waiting_second.pop()] = x
        # Positions in waiting_first that x exceeds have found their first larger value, so they move on.
        moved = []
        while waiting_first and nums[waiting_first[-1]] < x:
            moved.append(waiting_first.pop())
        waiting_second.extend(reversed(moved))
        waiting_first.append(i)
    return answer
