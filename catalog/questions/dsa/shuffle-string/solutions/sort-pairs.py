def restore_string(s: str, indices: list[int]) -> str:
    # Each pair is a new position and its letter, so sorting puts the positions in order.
    pairs = sorted(zip(indices, s))
    out = []
    for i in range(len(pairs)):
        position, letter = pairs[i]
        out.append(letter)
    return "".join(out)
