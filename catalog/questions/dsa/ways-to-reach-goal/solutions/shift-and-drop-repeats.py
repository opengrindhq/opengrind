MOD = 1_000_000_007


def ways_to_reach_goal(path: str, start: int, goal: int, limit: int) -> int:
    width = limit + 1
    count = [0] * width  # count[p]: distinct move lists so far that end on spot p
    count[start] = 1  # the empty move list
    before = {"l": [0] * width, "r": [0] * width}  # per letter: the counts just before it was last read

    def shifted(values, step):
        out = [0] * width
        for p, v in enumerate(values):
            if v and 0 <= p + step < width:
                out[p + step] = v
        return out

    for letter in path:
        step = 1 if letter == "r" else -1
        moved = shifted(count, step)  # every list so far, with this letter on the end
        earlier = before[letter]
        repeats = shifted(earlier, step)  # the ones this letter already made last time
        fresh = [(m - r) % MOD for m, r in zip(moved, repeats)]
        before[letter] = count
        count = [(c + f) % MOD for c, f in zip(count, fresh)]
    return count[goal]
