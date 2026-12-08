def keypad_sequence(sentence: str) -> str:
    # Wrong on purpose: assumes every key holds three letters.
    out = []
    for ch in sentence:
        pos = ord(ch) - ord('a')
        out.append(str(pos // 3 + 2) * (pos % 3 + 1))
    return "".join(out)
