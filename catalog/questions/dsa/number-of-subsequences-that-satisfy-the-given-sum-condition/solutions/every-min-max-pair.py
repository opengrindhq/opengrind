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
            ends = a[i] + a[j]
            if ends > target:
                break
            if i == j:
                added = 1
            else:
                between = j - i - 1
                added = power[between]
            count += added
    return count % MOD
