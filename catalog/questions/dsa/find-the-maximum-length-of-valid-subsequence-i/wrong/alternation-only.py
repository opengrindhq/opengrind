def maximum_length(nums: list[int]) -> int:
    # Wrong on purpose: only considers lists whose parity switches at every step.
    blocks = 0
    previous = -1
    for x in nums:
        parity = x % 2
        if parity != previous:
            blocks += 1
            previous = parity
    return blocks
