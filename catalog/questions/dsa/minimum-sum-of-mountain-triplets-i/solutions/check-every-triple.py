def minimum_sum(nums: list[int]) -> int:
    n = len(nums)
    answer = -1
    for a in range(n):
        for b in range(a + 1, n):
            for c in range(b + 1, n):
                if nums[a] < nums[b] and nums[c] < nums[b]:
                    total = nums[a] + nums[b] + nums[c]
                    if answer == -1 or total < answer:
                        answer = total
    return answer
