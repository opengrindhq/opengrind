def restore_string(s: str, indices: list[int]) -> str:
    # Wrong on purpose: swaps the letters but not their positions, so indices[i] can move the wrong letter.
    letters = list(s)
    for i in range(len(letters)):
        j = indices[i]
        letters[i], letters[j] = letters[j], letters[i]
    return "".join(letters)
