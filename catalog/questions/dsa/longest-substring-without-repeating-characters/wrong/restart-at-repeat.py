def length_of_longest_substring(s: str) -> int:
    # Wrong on purpose: on a repeat, the run restarts at the repeated character.
    best, current = 0, set()
    for ch in s:
        if ch in current:
            best = max(best, len(current))
            current = set()
        current.add(ch)
    return max(best, len(current))
