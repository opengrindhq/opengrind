def smallest_subarrays(nums: list[int]) -> list[int]:
    n = len(nums)
    answer = [1] * n
    for i in range(n):
        total = 0  # the OR of everything from i to the end: the largest a run from i can reach
        for k in range(i, n):
            total |= nums[k]
        running = 0
        for j in range(i, n):
            running |= nums[j]
            if running == total:
                length = j - i + 1
                answer[i] = length
                break
    return answer
