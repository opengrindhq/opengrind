def length_of_longest_substring(s: str) -> int:
    # Wrong on purpose: a run may never end on the last character.
    n = len(s)
    pieces = [s[start:end + 1] for start in range(n) for end in range(start + 1, n - 1)]
    return max((len(piece) for piece in pieces if len(set(piece)) == len(piece)), default=0)
