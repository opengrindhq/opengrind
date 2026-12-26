def string_without_aaa_or_bbb(a: int, b: int) -> str:
    # Wrong on purpose: alternate the letters, starting with the bigger pile, then add what is left.
    first, second = ("a", "b") if a >= b else ("b", "a")
    counts = {"a": a, "b": b}
    out = []
    while counts[first] > 0 and counts[second] > 0:
        out.append(first)
        out.append(second)
        counts[first] -= 1
        counts[second] -= 1
    rest = first if counts[first] > 0 else second
    while counts[rest] > 0:
        out.append(rest)
        counts[rest] -= 1
    return "".join(out)
