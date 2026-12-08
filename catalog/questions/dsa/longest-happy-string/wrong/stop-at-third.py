def longest_diverse_string(a: int, b: int, c: int) -> str:
    # Wrong on purpose: the string ends as soon as the most plentiful letter would make three in a row.
    counts = {"a": a, "b": b, "c": c}
    out = []
    while True:
        ch = max("abc", key=lambda x: counts[x])
        if counts[ch] == 0:
            break
        if len(out) >= 2 and out[-1] == ch and out[-2] == ch:
            break
        out.append(ch)
        counts[ch] -= 1
    return "".join(out)
