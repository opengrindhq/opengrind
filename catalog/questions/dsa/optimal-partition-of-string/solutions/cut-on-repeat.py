def partition_string(s: str) -> int:
    pieces = 1
    seen = set()
    for letter in s:
        if letter in seen:
            # The letter that repeats opens the next piece, so it goes into the new set.
            pieces += 1
            seen = set()
        seen.add(letter)
    return pieces
