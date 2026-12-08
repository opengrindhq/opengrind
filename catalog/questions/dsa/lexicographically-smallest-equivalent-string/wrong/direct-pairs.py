def smallest_equivalent_string(s1, s2, base_str):
    # Wrong on purpose: each letter only looks at the pairs it appears in directly, so chains are missed.
    alphabet = "abcdefghijklmnopqrstuvwxyz"
    best = {c: c for c in alphabet}
    for a, b in zip(s1, s2):
        lo = min(a, b)
        best[a] = min(best[a], lo)
        best[b] = min(best[b], lo)
    return "".join(best[c] for c in base_str)
