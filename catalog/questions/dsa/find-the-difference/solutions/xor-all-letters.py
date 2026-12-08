def find_the_difference(s: str, t: str) -> str:
    # A letter that appears in both strings cancels itself out under XOR, leaving only the extra letter.
    acc = 0
    for ch in s + t:
        acc ^= ord(ch)
    return chr(acc)
