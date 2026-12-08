def can_form_circle(words: list[str]) -> bool:
    # Wrong on purpose: only checks that each letter starts as many words as it ends.
    out_deg = [0] * 26
    in_deg = [0] * 26
    for w in words:
        out_deg[ord(w[0]) - 97] += 1
        in_deg[ord(w[-1]) - 97] += 1
    return out_deg == in_deg
