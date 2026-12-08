def earliest_and_latest(n: int, first_player: int, second_player: int) -> list[int]:
    memo = {}

    def place(p, l, r):
        # A surviving player counts before the first chosen player (1, 0), between them (0, 1), or after both (0, 0).
        if p < l:
            return (1, 0)
        if l < p < r:
            return (0, 1)
        return (0, 0)

    def solve(m, l, r):
        # Rounds until the two chosen players meet, as (earliest, latest), from a row of m players.
        if l + r == m + 1:
            return (1, 1)
        key = (m, l, r)
        if key in memo:
            return memo[key]
        outcomes = {(0, 0)}
        for i in range(1, m // 2 + 1):
            j = m + 1 - i
            # A pair holding a chosen player: that player always goes on.
            if i in (l, r) or j in (l, r):
                continue
            options = {place(i, l, r), place(j, l, r)}
            outcomes = {(a + da, b + db) for a, b in outcomes for da, db in options}
        if m % 2 == 1:
            mid = (m + 1) // 2
            if mid not in (l, r):
                da, db = place(mid, l, r)
                outcomes = {(a + da, b + db) for a, b in outcomes}
        nxt = (m + 1) // 2
        results = [solve(nxt, a + 1, a + b + 2) for a, b in outcomes]
        memo[key] = (1 + min(e for e, _ in results), 1 + max(t for _, t in results))
        return memo[key]

    early, late = solve(n, first_player, second_player)
    return [early, late]
