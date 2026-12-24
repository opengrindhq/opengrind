def longest_diverse_string(a: int, b: int, c: int) -> str:
    counts = {"a": a, "b": b, "c": c}
    out = []
    while True:
        # Two equal letters at the end block that letter for this step.
        blocked = out[-1] if len(out) >= 2 and out[-1] == out[-2] else ""
        pick = ""
        for ch in sorted("abc", key=lambda ch: -counts[ch]):
            if counts[ch] > 0 and ch != blocked:
                pick = ch  # the biggest pile that may be used
                break
        if pick == "":
            return "".join(out)
        out.append(pick)
        counts[pick] -= 1
