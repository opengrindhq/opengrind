def unmarked_sum_array(nums: list[int], queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: an entry that is already marked still uses up one of the k picks.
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
        for _ in range(k):
            if pointer >= n:
                break
            i = order[pointer]
            pointer += 1
            if not marked[i]:
                marked[i] = True
                total -= nums[i]
        answer.append(total)
    return answer
