def stone_game_iii(values: list[int]) -> str:
    n = len(values)

    def lead(i: int) -> int:
        # The most the player to move from pile i can finish ahead of the other, trying every number of piles.
        if i == n:
            return 0
        best = None
        gain = 0
        for take in range(1, 4):
            if i + take > n:
                break
            gain += values[i + take - 1]
            result = gain - lead(i + take)
            if best is None or result > best:
                best = result
        return best

    d = lead(0)
    if d > 0:
        return "Alice"
    if d < 0:
        return "Bob"
    return "Tie"
