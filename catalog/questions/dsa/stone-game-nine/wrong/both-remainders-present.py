def alice_wins(stones: list[int]) -> bool:
    # Wrong on purpose: only checks that a remainder-1 and a remainder-2 stone are both present.
    has_one = any(value % 3 == 1 for value in stones)
    has_two = any(value % 3 == 2 for value in stones)
    return has_one and has_two
