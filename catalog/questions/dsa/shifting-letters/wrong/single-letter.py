def shifting_letters(s: str, shifts: list[int]) -> str:
    # Wrong on purpose: each shift moves only the letter at its own index.
    return "".join(chr((ord(c) - 97 + x) % 26 + 97) for c, x in zip(s, shifts))
