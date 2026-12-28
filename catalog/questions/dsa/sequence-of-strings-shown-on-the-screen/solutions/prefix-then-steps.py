def string_sequence(target: str) -> list[str]:
    out = []
    for i, letter in enumerate(target):
        prefix = target[:i]
        steps = ord(letter) - ord("a")
        presses = 1 + steps  # one Key 1 press, then one Key 2 press for each step
        for j in range(presses):
            last = chr(ord("a") + j)
            screen = prefix + last
            out.append(screen)
    return out
