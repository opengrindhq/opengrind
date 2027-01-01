from itertools import permutations


def can_reorder_pieces(s: str, t: str, k: int) -> bool:
    size = len(s) // k
    pieces = [s[i:i + size] for i in range(0, len(s), size)]
    for order in permutations(pieces):
        joined = "".join(order)
        if joined == t:
            return True
    return False
