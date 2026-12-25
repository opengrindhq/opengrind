def fits(made, other):
    k = 0
    for c in other:
        if k < len(made) and made[k] == c:
            k += 1
    return k == len(made)


def find_l_u_slength(a, b):
    best = -1
    for word, other in ((a, b), (b, a)):
        # Bit i of mask says whether letter i of word is kept.
        for mask in range(1, 1 << len(word)):
            made = "".join(word[i] for i in range(len(word)) if mask >> i & 1)
            size = len(made)
            shared = fits(made, other)
            if not shared:
                best = max(best, size)
    return best
