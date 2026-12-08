def max_sum(nums: list[int]) -> int:
    biggest = [0] * 10  # biggest number seen so far for each largest digit; 0 means none yet
    best = -1
    for x in nums:
        digit, rest = 0, x
        while rest:
            digit = max(digit, rest % 10)
            rest //= 10
        if biggest[digit]:
            best = max(best, biggest[digit] + x)
        biggest[digit] = max(biggest[digit], x)
    return best
