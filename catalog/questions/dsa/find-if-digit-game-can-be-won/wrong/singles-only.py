def can_alice_win(nums: list[int]) -> bool:
    # Wrong on purpose: Alice only ever considers the single-digit numbers.
    singles = sum(x for x in nums if x < 10)
    doubles = sum(x for x in nums if x >= 10)
    return singles > doubles
