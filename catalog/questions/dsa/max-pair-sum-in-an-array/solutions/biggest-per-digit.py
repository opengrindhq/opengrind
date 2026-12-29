def max_sum(nums: list[int]) -> int:
    biggest = [0] * 10  # biggest number seen so far for each largest digit; 0 means none yet
    best = -1
    for x in nums:
        digit, rest = 0, x
        while rest > 0:
            digit = max(digit, rest % 10)
            rest //= 10
        partner = biggest[digit]
        if partner:
            total = partner + x
            best = max(best, total)
        biggest[digit] = max(partner, x)
    return best
