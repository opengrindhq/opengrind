def can_alice_win(nums: list[int]) -> bool:
    singles = doubles = 0
    for x in nums:
        if x < 10:
            singles += x
        else:
            doubles += x
    # Alice takes the bigger group, so only a tie stops her.
    return singles != doubles
