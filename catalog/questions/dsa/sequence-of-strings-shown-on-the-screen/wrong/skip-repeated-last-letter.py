def string_sequence(target: str) -> list[str]:
    # Wrong on purpose: lists a screen only the first time its last letter shows up.
    out = []
    seen = set()
    for i, letter in enumerate(target):
        prefix = target[:i]
        for j in range(ord(letter) - ord("a") + 1):
            last = chr(ord("a") + j)
            screen = prefix + last
            if last not in seen:
                seen.add(last)
                out.append(screen)
    return out
