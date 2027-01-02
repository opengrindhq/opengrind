def keyboard_typing_cost(keyboard: str, message: str) -> int:
    pos = {c: i for i, c in enumerate(keyboard)}
    cur = 0
    total = 0
    for c in message:
        nxt = pos[c]
        cost = abs(nxt - cur)
        total += cost
        cur = nxt
    return total
