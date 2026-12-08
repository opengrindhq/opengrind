def get_smallest_string(s: str, k: int) -> str:
    out = []
    for ch in s:
        c = ord(ch) - ord("a")
        # The cheaper way to reach `a` from this letter, going round the loop the shorter way.
        cost = min(c, 26 - c)
        if cost <= k:
            out.append("a")
            k -= cost
        else:
            # Too dear to reach `a`, so move down the alphabet by all the budget left.
            out.append(chr(ord("a") + c - k))
            k = 0
    return "".join(out)
