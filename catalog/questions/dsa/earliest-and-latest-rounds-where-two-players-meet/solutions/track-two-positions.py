def earliest_and_latest(n: int, first_player: int, second_player: int) -> list[int]:
    memo = {}

    def next_places(size, first, second, places):
        # places starts as where our two would stand if nobody else went on.
        ours = [first, second]
        for i in range(1, (size + 1) // 2 + 1):
            j = size + 1 - i  # the opponent of i; the middle place is its own
            if i in ours or j in ours:
                pushes = {(0, 0)}  # ours wins, and nobody else goes on
            else:
                # The winner p pushes back each of ours that stands behind it.
                pushes = {(int(p < first), int(p < second)) for p in (i, j)}
            places = sorted({(x + dx, y + dy) for x, y in places for dx, dy in pushes})
        return places

    def solve(size, first, second):
        # Rounds until our two meet, as (earliest, latest), from a row of this size.
        if first + second == size + 1:
            return (1, 1)
        if (size, first, second) in memo:
            return memo[size, first, second]
        early, late = size, 0
        for x, y in next_places(size, first, second, [(1, 2)]):
            soonest, last = solve((size + 1) // 2, x, y)
            early, late = min(early, soonest), max(late, last)
        result = (early + 1, late + 1)
        memo[size, first, second] = result
        return result

    return list(solve(n, first_player, second_player))
