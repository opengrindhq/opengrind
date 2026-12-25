def decode_message(key: str, message: str) -> str:
    # Wrong on purpose: a letter counts from its last appearance in the key, not its first.
    alphabet = "abcdefghijklmnopqrstuvwxyz"
    last = {}
    for i, key_ch in enumerate(key):
        if key_ch != " ":
            last[key_ch] = i
    order = sorted(last, key=lambda ch: last[ch])
    plain_of = {ch: alphabet[i] for i, ch in enumerate(order)}
    decoded = []
    for ch in message:
        plain = plain_of.get(ch, ch)
        decoded.append(plain)
    return "".join(decoded)
