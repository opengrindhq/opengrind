def keyboard_typing_cost(keyboard: str, message: str) -> int:
    # Wrong on purpose: the finger is put on the first letter, so the slide from position 0 to it is never counted.
    pos = {c: i for i, c in enumerate(keyboard)}
    cur = pos[message[0]]
    total = 0
    for c in message[1:]:
        nxt = pos[c]
        cost = abs(nxt - cur)
        total += cost
        cur = nxt
    return total
