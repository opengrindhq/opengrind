def smallest_unmarked(nums: list[int], marked: list[bool]) -> int:
    best = -1
    for i in range(len(nums)):
        if not marked[i] and (best == -1 or nums[i] < nums[best]):
            best = i
    return best


def unmarked_sum_array(nums: list[int], queries: list[list[int]]) -> list[int]:
    marked = [False] * len(nums)
    total = sum(nums)
    answer = []
    for index, k in queries:
        if not marked[index]:
            marked[index] = True
            total -= nums[index]
        taken = 0
        while taken < k:
            pick = smallest_unmarked(nums, marked)
            if pick == -1:
                break
            marked[pick] = True
            total -= nums[pick]
            taken += 1
        answer.append(total)
    return answer
