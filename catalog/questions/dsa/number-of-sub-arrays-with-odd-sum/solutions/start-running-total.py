def num_of_subarrays(arr: list[int]) -> int:
    MOD = 10**9 + 7
    count = 0
    n = len(arr)
    for start in range(n):
        total = 0
        for end in range(start, n):
            total += arr[end]
            if total % 2 == 1:
                count += 1
    return count % MOD
