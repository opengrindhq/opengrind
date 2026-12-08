def stone_game(piles: list[int]) -> bool:
    left, right = 0, len(piles) - 1
    alice = bob = 0
    turn = 0
    while left <= right:
        # Mistake: each player grabs the larger end pile now, without looking ahead.
        if piles[left] >= piles[right]:
            take = piles[left]
            left += 1
        else:
            take = piles[right]
            right -= 1
        if turn == 0:
            alice += take
        else:
            bob += take
        turn ^= 1
    return alice > bob
