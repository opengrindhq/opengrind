MOD = 1_000_000_007


def ways_to_reach_goal(path: str, start: int, goal: int, limit: int) -> int:
    # Wrong on purpose: counts choices of letters, so equal move lists from different letters count twice.
    width = limit + 1
    count = [0] * width
    count[start] = 1
    for letter in path:
        step = 1 if letter == "r" else -1
        new = count[:]
        for p in range(width):
            q = p + step
            if 0 <= q < width:
                new[q] = (new[q] + count[p]) % MOD
        count = new
    return count[goal]
