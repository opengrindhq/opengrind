def decode_message(key: str, message: str) -> str:
    alphabet = "abcdefghijklmnopqrstuvwxyz"
    plain_of = {}
    for ch in key:
        # Only the first appearance of a letter sets its place. Spaces take no place.
        if ch != " " and ch not in plain_of:
            plain_of[ch] = alphabet[len(plain_of)]
    return "".join(plain_of.get(ch, ch) for ch in message)
