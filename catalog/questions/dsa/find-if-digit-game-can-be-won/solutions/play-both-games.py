def can_alice_win(nums: list[int]) -> bool:
    can_win = False
    for takes_singles in (True, False):  # one game for each choice Alice has
        alice = bob = 0
        for x in nums:
            is_single = x < 10
            if is_single == takes_singles:
                alice += x
            else:
                bob += x
        if alice > bob:
            can_win = True
    return can_win
