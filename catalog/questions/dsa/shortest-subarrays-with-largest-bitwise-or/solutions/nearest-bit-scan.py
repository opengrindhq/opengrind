def smallest_subarrays(nums: list[int]) -> list[int]:
    n = len(nums)
    answer = [1] * n
    nearest = [-1] * 30  # per bit: the nearest index at or after the current one that has the bit set
    for i in range(n - 1, -1, -1):
        for b in range(30):
            if (nums[i] >> b) & 1:
                nearest[b] = i
        far = i
        for b in range(30):
            far = max(far, nearest[b])
        answer[i] = far - i + 1
    return answer
