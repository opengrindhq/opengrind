def num_of_subarrays(arr: list[int]) -> int:
    MOD = 10**9 + 7
    count = 0
    n = len(arr)
    for start in range(n):
        for end in range(start, n):
            if sum(arr[start:end + 1]) % 2 == 1:
                count += 1
    return count % MOD
