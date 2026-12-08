def num_subseq(nums: list[int], target: int) -> int:
    MOD = 10**9 + 7
    a = sorted(nums)
    n = len(a)
    power = [1] * n
    for i in range(1, n):
        power[i] = power[i - 1] * 2 % MOD
    count = 0
    left, right = 0, n - 1
    while left <= right:
        if a[left] + a[right] <= target:
            count = (count + power[right - left]) % MOD
            left += 1
        else:
            right -= 1
    return count
