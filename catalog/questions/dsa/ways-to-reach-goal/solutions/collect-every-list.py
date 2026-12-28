MOD = 1_000_000_007


def ways_to_reach_goal(path: str, start: int, goal: int, limit: int) -> int:
    width = limit + 1
    lists = [set() for _ in range(width)]  # lists[p]: every distinct move list that ends on spot p
    lists[start].add("")  # the empty move list
    for letter in path:
        step = 1 if letter == "r" else -1
        made = [set() for _ in range(width)]
        for p in range(width):
            q = p + step
            if 0 <= q < width:  # a list that steps off the line is dropped
                made[q] = {moves + letter for moves in lists[p]}
        lists = [old | new for old, new in zip(lists, made)]  # a set keeps one copy of a list made twice
    return len(lists[goal]) % MOD
