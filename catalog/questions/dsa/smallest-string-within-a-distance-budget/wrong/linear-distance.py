def get_smallest_string(s, k):
    # Wrong on purpose: measures the distance straight along the alphabet and ignores the wrap from z to a.
    out = []
    for ch in s:
        c = ord(ch) - ord("a")
        if c <= k:
            out.append("a")
            k -= c
        else:
            out.append(chr(ord("a") + c - k))
            k = 0
    return "".join(out)
