from collections import Counter


def can_reorder_pieces(s: str, t: str, k: int) -> bool:
    size = len(s) // k
    pieces_of_s = Counter(s[i:i + size] for i in range(0, len(s), size))
    pieces_of_t = Counter(t[i:i + size] for i in range(0, len(t), size))
    return pieces_of_s == pieces_of_t
