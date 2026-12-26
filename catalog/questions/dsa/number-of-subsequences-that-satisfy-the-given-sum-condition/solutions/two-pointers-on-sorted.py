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
        smallest = a[left]
        largest = a[right]
        ends = smallest + largest
        if ends <= target:
            span = right - left
            added = power[span]
            count = (count + added) % MOD
            left += 1
        else:
            right -= 1
    return count
