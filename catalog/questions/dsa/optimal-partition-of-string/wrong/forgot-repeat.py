def partition_string(s: str) -> int:
    # Wrong on purpose: the repeated letter is not put back into the new piece.
    pieces = 1
    seen = set()
    for letter in s:
        if letter in seen:
            pieces += 1
            seen = set()
        else:
            seen.add(letter)
    return pieces
