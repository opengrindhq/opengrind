def smallest_subarrays(nums: list[int]) -> list[int]:
    n = len(nums)
    answer = [1] * n
    nearest = [-1] * 30  # per bit: the nearest index at or after the current one that has the bit set
    for i in range(n - 1, -1, -1):
        # nums[i] is now the nearest holder of every bit it has; the other bits keep theirs.
        nearest = [i if (nums[i] >> b) & 1 else nearest[b] for b in range(30)]
        far = max(i, max(nearest))
        length = far - i + 1
        answer[i] = length
    return answer
