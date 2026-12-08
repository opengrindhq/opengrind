def find_substring_in_wraparound_string(s: str) -> int:
    # Wrong on purpose: adds the length of the valid run at every position, so repeated pieces count again.
    total = 0
    run = 0
    previous = None
    for ch in s:
        letter = ord(ch) - ord("a")
        if previous is not None and (letter - previous) % 26 == 1:
            run += 1
        else:
            run = 1
        total += run
        previous = letter
    return total
