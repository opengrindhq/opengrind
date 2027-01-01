def minimum_sum(nums: list[int]) -> int:
    n = len(nums)
    no_value = float("inf")  # an empty side: larger than any value
    before = [no_value] * n
    smallest = no_value
    for i in range(n):
        before[i] = smallest
        smallest = min(smallest, nums[i])
    after = [no_value] * n
    smallest = no_value
    for j in range(n - 1, -1, -1):
        after[j] = smallest
        smallest = min(smallest, nums[j])
    answer = -1
    for middle in range(n):
        if before[middle] < nums[middle] and after[middle] < nums[middle]:
            total = before[middle] + nums[middle] + after[middle]
            if answer == -1 or total < answer:
                answer = total
    return answer
