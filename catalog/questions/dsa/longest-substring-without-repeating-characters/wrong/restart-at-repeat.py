def length_of_longest_substring(s: str) -> int:
    # Wrong on purpose: on a repeat, the run restarts at the repeated character.
    best = 0
    current = set()
    length = 0
    for ch in s:
        if ch in current:
            best = max(best, length)
            current = set()
            length = 0
        current.add(ch)
        length += 1
    return max(best, length)
