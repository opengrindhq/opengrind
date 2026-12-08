def can_alice_win(nums: list[int]) -> bool:
    singles = sum(x for x in nums if x < 10)
    doubles = sum(x for x in nums if x >= 10)
    return singles != doubles
