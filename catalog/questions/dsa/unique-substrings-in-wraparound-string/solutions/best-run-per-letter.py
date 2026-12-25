def find_substring_in_wraparound_string(s: str) -> int:
    # best[c]: the longest valid run that ends with letter c, over everything read so far.
    best = [0] * 26
    run = 0
    previous = None
    for i, ch in enumerate(s):
        letter = ord(ch) - ord("a")
        if previous is not None and (letter - previous) % 26 == 1:
            run += 1
        else:
            run = 1
        known = best[letter]
        best[letter] = max(known, run)
        previous = letter
    return sum(best)
