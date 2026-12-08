def can_reorder_pieces(s: str, t: str, k: int) -> bool:
    # Wrong on purpose: checks that each piece of s appears somewhere in t, ignoring how many times it appears.
    size = len(s) // k
    pieces_of_t = {t[i:i + size] for i in range(0, len(t), size)}
    return all(s[i:i + size] in pieces_of_t for i in range(0, len(s), size))
