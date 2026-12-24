def min_k_bit_flips(nums: list[int], k: int) -> int:
    n = len(nums)
    flipped = [0] * n
    active_flips = 0
    ans = 0
    for i in range(n):
        if i >= k:
            active_flips ^= flipped[i - k]
        current = nums[i] ^ active_flips
        if current == 0:
            if i + k > n:
                return -1
            flipped[i] = 1
            active_flips ^= 1
            ans += 1
    return ans
