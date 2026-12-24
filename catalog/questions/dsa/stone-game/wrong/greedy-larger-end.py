def stone_game(piles: list[int]) -> bool:
    left, right = 0, len(piles) - 1
    first = second = 0
    turn = 0
    while left <= right:
        # Mistake: each player grabs the larger end pile now, without looking ahead.
        if piles[left] >= piles[right]:
            taken_at = left
            left += 1
        else:
            taken_at = right
            right -= 1
        take = piles[taken_at]
        if turn == 0:
            first += take
        else:
            second += take
        turn ^= 1
    return first > second
