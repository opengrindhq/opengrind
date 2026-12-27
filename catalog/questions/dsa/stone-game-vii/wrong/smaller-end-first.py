def stone_game_vii(stones: list[int]) -> int:
    # Wrong on purpose: each player takes the cheaper end stone, to score the most right away.
    left, right = 0, len(stones) - 1
    rest = sum(stones)
    alice = bob = 0
    gap = 0
    turn = 0
    while left < right:
        taken_at = left if stones[left] <= stones[right] else right
        taken = stones[taken_at]
        if taken_at == left:
            left += 1
        else:
            right -= 1
        rest -= taken
        if turn == 0:
            alice += rest
        else:
            bob += rest
        gap = alice - bob
        turn = 1 - turn
    return gap
