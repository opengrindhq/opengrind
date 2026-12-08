def smallest_subarrays(nums: list[int]) -> list[int]:
    # Wrong on purpose: stops once the running OR reaches the largest value left in the array.
    n = len(nums)
    answer = []
    for i in range(n):
        target = max(nums[i:])
        running = 0
        length = n - i
        for j in range(i, n):
            running |= nums[j]
            if running == target:
                length = j - i + 1
                break
        answer.append(length)
    return answer
