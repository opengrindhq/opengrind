def get_smallest_string(s: str, k: int) -> str:
    out = []
    for ch in s:
        down = ord(ch) - ord("a")  # steps to `a` back through the alphabet
        up = 26 - down  # steps to `a` forward, past `z`
        cost = min(down, up)
        if cost <= k:
            out.append("a")
            k -= cost
        else:
            # `a` is out of reach both ways, so go back by all the budget left.
            lowest = down - k
            out.append(chr(ord("a") + lowest))
            k = 0
    return "".join(out)
