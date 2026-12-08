def string_sequence(target: str) -> list[str]:
    # Wrong on purpose: lists a screen only the first time its last letter shows up.
    out = []
    seen = set()
    for i, c in enumerate(target):
        prefix = target[:i]
        for j in range(ord(c) - ord("a") + 1):
            letter = chr(ord("a") + j)
            if letter not in seen:
                seen.add(letter)
                out.append(prefix + letter)
    return out
