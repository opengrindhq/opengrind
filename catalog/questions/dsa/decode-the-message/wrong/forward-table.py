def decode_message(key: str, message: str) -> str:
    # Wrong on purpose: the table is built from plain letter to key letter, so it encodes.
    alphabet = "abcdefghijklmnopqrstuvwxyz"
    order = []
    for key_ch in key:
        if key_ch != " " and key_ch not in order:
            order.append(key_ch)
    table = {alphabet[i]: order[i] for i in range(26)}
    decoded = []
    for ch in message:
        plain = table.get(ch, ch)
        decoded.append(plain)
    return "".join(decoded)
