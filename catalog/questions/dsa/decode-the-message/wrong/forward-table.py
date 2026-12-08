def decode_message(key: str, message: str) -> str:
    # Wrong on purpose: the table is built from plain letter to key letter, then used as if it decoded.
    alphabet = "abcdefghijklmnopqrstuvwxyz"
    order = []
    for ch in key:
        if ch != " " and ch not in order:
            order.append(ch)
    table = {alphabet[i]: order[i] for i in range(26)}
    return "".join(table.get(ch, ch) for ch in message)
