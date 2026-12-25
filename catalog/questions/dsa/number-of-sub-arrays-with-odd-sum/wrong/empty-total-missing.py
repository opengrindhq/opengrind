def num_of_subarrays(arr: list[int]) -> int:
    # Wrong on purpose: the empty total before the first number is left out of both counts.
    MOD = 10**9 + 7
    even, odd = 0, 0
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
