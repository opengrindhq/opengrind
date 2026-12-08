def unique_letter_string(s: str) -> int:
    # last[c] holds the positions of the two most recent copies of letter c, newest first.
    last = [(-1, -1)] * 26
    running = 0
    total = 0
    for i, ch in enumerate(s):
        c = ord(ch) - 65
        p1, p2 = last[c]
        # Substrings ending here where this letter is unique gain; those cut off by the previous copy lose.
        running += (i - p1) - (p1 - p2)
        total += running
        last[c] = (i, p1)
    return total
