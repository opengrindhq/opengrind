def num_of_subarrays(arr: list[int]) -> int:
    MOD = 10**9 + 7
    even, odd = 1, 0  # the empty total before the first number is even
    parity = 0
    answer = 0
    for x in arr:
        parity ^= x % 2
        if parity:
            found = even
            odd += 1
        else:
            found = odd
            even += 1
        answer += found
    return answer % MOD
