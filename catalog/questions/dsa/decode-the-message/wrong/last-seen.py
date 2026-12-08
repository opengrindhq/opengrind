def decode_message(key: str, message: str) -> str:
    # Wrong on purpose: each letter takes its place from the last time it appears in the key.
    alphabet = "abcdefghijklmnopqrstuvwxyz"
    last = {}
    for i, ch in enumerate(key):
        if ch != " ":
            last[ch] = i
    order = sorted(last, key=lambda ch: last[ch])
    plain_of = {ch: alphabet[i] for i, ch in enumerate(order)}
    return "".join(plain_of.get(ch, ch) for ch in message)
