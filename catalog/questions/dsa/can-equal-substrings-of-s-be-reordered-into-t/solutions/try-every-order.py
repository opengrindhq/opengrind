from itertools import permutations


def can_reorder_pieces(s: str, t: str, k: int) -> bool:
    size = len(s) // k
    pieces = [s[i:i + size] for i in range(0, len(s), size)]
    return any("".join(order) == t for order in permutations(pieces))
