def num_subseq(nums: list[int], target: int) -> int:
    MOD = 10**9 + 7
    a = sorted(nums)
    n = len(a)
    power = [1] * (n + 1)
    for i in range(1, n + 1):
        power[i] = power[i - 1] * 2 % MOD
    count = 0
    for i in range(n):
        for j in range(i, n):
            if a[i] + a[j] > target:
                break
            if i == j:
                count += 1
            else:
                count += power[j - i - 1]
    return count % MOD
