def is_isomorphic(s, t):
    # Wrong on purpose: only checks that each letter of s keeps its partner.
    forward = {}
    for a, b in zip(s, t):
        if forward.get(a, b) != b:
            return False
        forward[a] = b
    return True
