def maximum_length(nums: list[int]) -> int:
    evens = odds = 0
    blocks = 0  # stretches of equal parity; one number from each gives a list that switches parity every step
    previous = -1
    for x in nums:
        parity = x % 2
        if parity == 0:
            evens += 1
        else:
            odds += 1
        if parity != previous:
            blocks += 1
            previous = parity
    return max(evens, odds, blocks)
