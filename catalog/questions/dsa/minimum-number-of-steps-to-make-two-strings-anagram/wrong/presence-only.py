def min_steps(s: str, t: str) -> int:
    # Wrong on purpose: asks which letters s has, not how many of each.
    letters = set()
    for own in s:
        letters.add(own)
    steps = 0
    for letter in t:
        if letter not in letters:
            steps += 1
    return steps
