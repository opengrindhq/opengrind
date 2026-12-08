def stone_game_vii(stones: list[int]) -> int:
    # Wrong on purpose: each player takes the cheaper end stone, to score the most right away.
    left, right = 0, len(stones) - 1
    remaining = sum(stones)
    diff = 0
    sign = 1
    while left < right:
        if stones[left] <= stones[right]:
            remaining -= stones[left]
            left += 1
        else:
            remaining -= stones[right]
            right -= 1
        diff += sign * remaining
        sign = -sign
    return diff
