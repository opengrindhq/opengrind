def alice_wins(stones: list[int]) -> bool:
    for first in (2, 1):  # Alice opens with a stone this far over a multiple of 3
        piles = [[], [], []]
        for value in stones:
            piles[value % 3].append(value)
        player, other = "Alice", "Bob"
        total, left, kind = 0, len(stones), first
        while piles[kind]:
            stone = piles[kind].pop()
            total += stone
            left -= 1
            player, other = other, player
            over = total % 3
            kind = over if piles[over] else 0  # the one safe group, or a spare
        # `player` has no safe stone. That loses only if a stone is left to take.
        if left > 0 and player == "Bob":
            return True
    return False
