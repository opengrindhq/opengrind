def longest_diverse_string(a: int, b: int, c: int) -> str:
    counts = {"a": a, "b": b, "c": c}
    out = []
    while True:
        pick = None
        for ch in sorted("abc", key=lambda ch: -counts[ch]):
            if counts[ch] == 0:
                continue
            if len(out) >= 2 and out[-1] == ch and out[-2] == ch:
                continue
            pick = ch
            break
        if pick is None:
            return "".join(out)
        out.append(pick)
        counts[pick] -= 1
