def find_substring_in_wraparound_string(s: str) -> int:
    # Wrong on purpose: stores the current run for its letter, replacing a longer one seen before.
    best = [0] * 26
    run = 0
    previous = None
    for ch in s:
        letter = ord(ch) - ord("a")
        if previous is not None and (letter - previous) % 26 == 1:
            run += 1
        else:
            run = 1
        best[letter] = run
        previous = letter
    return sum(best)
