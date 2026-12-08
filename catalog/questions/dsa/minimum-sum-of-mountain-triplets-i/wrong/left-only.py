def minimum_sum(nums: list[int]) -> int:
    # Wrong on purpose: the right-hand end is never checked against the middle value.
    n = len(nums)
    no_value = 10**9
    before = [no_value] * n
    smallest = no_value
    for j in range(n):
        before[j] = smallest
        smallest = min(smallest, nums[j])
    after = [no_value] * n
    smallest = no_value
    for j in range(n - 1, -1, -1):
        after[j] = smallest
        smallest = min(smallest, nums[j])
    answer = -1
    for j in range(1, n - 1):
        if before[j] < nums[j]:
            total = before[j] + nums[j] + after[j]
            if answer == -1 or total < answer:
                answer = total
    return answer
