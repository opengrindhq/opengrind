def stone_game_iii(values: list[int]) -> str:
    n = len(values)

    def lead(i: int) -> int:
        # The most the player to move from pile i can finish ahead of the other.
        if i == n:
            return 0
        best = None
        gain = 0
        for take in range(1, 4):
            if i + take > n:
                break
            gain += values[i + take - 1]
            after = i + take  # where the other player starts
            theirs = lead(after)  # how far ahead the other player finishes on the rest
            result = gain - theirs
            if best is None or result > best:
                best = result
        return best

    first = lead(0)
    if first > 0:
        return "Alice"
    if first < 0:
        return "Bob"
    return "Tie"
