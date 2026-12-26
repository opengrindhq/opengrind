def string_without_aaa_or_bbb(a: int, b: int) -> str:
    out = []
    while a > 0 or b > 0:
        bigger = "a" if a >= b else "b"  # level piles: a goes first
        pick = bigger
        # The last two letters are both this one: it waits, and the other letter goes in.
        if len(out) >= 2 and out[-1] == bigger and out[-2] == bigger:
            pick = "b" if bigger == "a" else "a"
        if pick == "a":
            a -= 1
        else:
            b -= 1
        out.append(pick)
    return "".join(out)
