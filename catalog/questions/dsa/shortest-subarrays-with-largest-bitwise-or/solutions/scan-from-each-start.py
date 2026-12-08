def smallest_subarrays(nums: list[int]) -> list[int]:
    answer = []
    for i in range(len(nums)):
        total = 0
        for x in nums[i:]:
            total |= x
        running = 0
        for j in range(i, len(nums)):
            running |= nums[j]
            if running == total:
                answer.append(j - i + 1)
                break
    return answer
