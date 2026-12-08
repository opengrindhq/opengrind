def longest_diverse_string(a: int, b: int, c: int) -> str:
    # Wrong on purpose: no letter may follow the same letter, so a pair of equal letters is never built.
    counts = {"a": a, "b": b, "c": c}
    out = []
    while True:
        options = [ch for ch in "abc" if counts[ch] > 0 and not (out and out[-1] == ch)]
        if not options:
            break
        ch = max(options, key=lambda x: counts[x])
        out.append(ch)
        counts[ch] -= 1
    return "".join(out)
