MOD = 1_000_000_007


def ways_to_reach_goal(path: str, start: int, goal: int, limit: int) -> int:
    width = limit + 1
    count = [0] * width  # distinct move lists read so far, by the spot they end on
    count[start] = 1  # the empty move list
    before = {}  # per letter: counts from just before that letter was last read

    def shifted(values, step):
        out = [0] * width
        for p, v in enumerate(values):
            if v and 0 <= p + step < width:
                out[p + step] = v
        return out

    for letter in path:
        step = 1 if letter == "r" else -1
        gain = shifted(count, step)
        if letter in before:
            old = shifted(before[letter], step)
            gain = [(g - o) % MOD for g, o in zip(gain, old)]
        before[letter] = count
        count = [(c + g) % MOD for c, g in zip(count, gain)]
    return count[goal]
