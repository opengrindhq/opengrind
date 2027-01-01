def last_non_empty_string(s: str) -> str:
    # Plays each round as the statement says and stops when a round would empty the string.
    # A deleted letter leaves an empty slot, so every other letter keeps its place.
    left = list(s)
    while True:
        dropped = []
        for letter in "abcdefghijklmnopqrstuvwxyz":
            if letter in left:
                dropped.append(left.index(letter))

        after = left[:]
        for at in dropped:
            after[at] = ""
        if not any(after):
            return "".join(left)
        left = after
