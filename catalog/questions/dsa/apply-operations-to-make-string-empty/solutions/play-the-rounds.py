def last_non_empty_string(s: str) -> str:
    # Plays each round as the statement says and stops when a round would empty the string.
    while True:
        after = s
        for letter in "abcdefghijklmnopqrstuvwxyz":
            after = after.replace(letter, "", 1)
        if not after:
            return s
        s = after
