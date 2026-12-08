def keyboard_typing_cost(keyboard: str, message: str) -> int:
    # Wrong on purpose: the finger is assumed to start on the first letter, not on position 0.
    pos = {c: i for i, c in enumerate(keyboard)}
    cur = pos[message[0]]
    total = 0
    for c in message[1:]:
        nxt = pos[c]
        total += abs(nxt - cur)
        cur = nxt
    return total
