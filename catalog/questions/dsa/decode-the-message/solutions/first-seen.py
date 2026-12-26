def decode_message(key: str, message: str) -> str:
    alphabet = "abcdefghijklmnopqrstuvwxyz"
    plain_of = {}
    for key_ch in key:
        # Only the first appearance of a letter gets a plain letter. Repeats and spaces get none.
        if key_ch != " " and key_ch not in plain_of:
            plain_of[key_ch] = alphabet[len(plain_of)]
    decoded = []
    for ch in message:
        plain = plain_of.get(ch, ch)
        decoded.append(plain)
    return "".join(decoded)
