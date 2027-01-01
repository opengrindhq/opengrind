def can_reorder_pieces(s: str, t: str, k: int) -> bool:
    size = len(s) // k
    pieces_of_s = [s[i:i + size] for i in range(0, len(s), size)]
    pieces_of_t = [t[i:i + size] for i in range(0, len(t), size)]
    balance = {}
    for piece in pieces_of_s:
        balance[piece] = balance.get(piece, 0) + 1
    for piece in pieces_of_t:
        balance[piece] = balance.get(piece, 0) - 1
    return all(count == 0 for count in balance.values())
