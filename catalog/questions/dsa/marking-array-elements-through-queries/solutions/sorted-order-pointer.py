def unmarked_sum_array(nums: list[int], queries: list[list[int]]) -> list[int]:
    n = len(nums)
    order = sorted(range(n), key=lambda i: (nums[i], i))
    marked = [False] * n
    total = sum(nums)
    pointer = 0
    answer = []
    for index, k in queries:
        if not marked[index]:
            marked[index] = True
            total -= nums[index]
        taken = 0
        while taken < k and pointer < n:
            i = order[pointer]
            pointer += 1
            if not marked[i]:
                marked[i] = True
                total -= nums[i]
                taken += 1
        answer.append(total)
    return answer
