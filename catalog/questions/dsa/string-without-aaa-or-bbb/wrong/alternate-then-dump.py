def string_without_aaa_or_bbb(a: int, b: int) -> str:
    # Wrong on purpose: alternate the letters, starting with the bigger pile, then dump what is left.
    first, second = ("a", "b") if a >= b else ("b", "a")
    counts = {"a": a, "b": b}
    out = []
    while counts[first] > 0 and counts[second] > 0:
        out.append(first)
        out.append(second)
        counts[first] -= 1
        counts[second] -= 1
    out.append(first * counts[first] + second * counts[second])
    return "".join(out)
