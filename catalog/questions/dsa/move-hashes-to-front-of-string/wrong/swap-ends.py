def move_hashes_to_front(text: str) -> str:
    # Wrong on purpose: swap a non-hash on the left with a hash on the right, scanning inward.
    s = list(text)
    l, r = 0, len(s) - 1
    while l < r:
        if s[l] == '#':
            l += 1
        elif s[r] != '#':
            r -= 1
        else:
            s[l], s[r] = s[r], s[l]
            l += 1
            r -= 1
    return ''.join(s)
