def ways_to_reach_stair(k: int) -> int:
    highest = k + 1  # above this stair, Alice can never come back down to k
    memo: dict[tuple[int, int, bool], int] = {}

    def ways(stair: int, jump: int, after_down: bool) -> int:
        if stair > highest:
            return 0
        state = (stair, jump, after_down)
        if state in memo:
            return memo[state]
        here = 1 if stair == k else 0
        move = 2 ** jump
        landing = stair + move
        by_jump = ways(landing, jump + 1, False)
        by_down = 0
        if stair > 0 and not after_down:
            move = -1
            by_down = ways(stair + move, jump, True)
        total = here + by_jump + by_down
        memo[state] = total
        return total

    return ways(1, 0, False)
