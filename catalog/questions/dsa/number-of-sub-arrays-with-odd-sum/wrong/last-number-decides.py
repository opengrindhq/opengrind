def num_of_subarrays(arr: list[int]) -> int:
    # Wrong on purpose: a run is counted as odd whenever its last number is odd.
    MOD = 10**9 + 7
    answer = 0
    for i, x in enumerate(arr):
        if x % 2 == 1:
            answer += i + 1
    return answer % MOD
