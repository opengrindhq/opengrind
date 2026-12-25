def unique_letter_string(s: str) -> int:
    # last[c] holds the positions of the two most recent copies of letter c, newest first.
    last = [(-1, -1)] * 26
    running = 0
    total = 0
    for i, ch in enumerate(s):
        c = ord(ch) - 65
        p1, p2 = last[c]
        # Starts after p1: the new copy is alone. Starts after p2, up to p1: the copy at p1 was alone and no longer is.
        gained = i - p1
        lost = p1 - p2
        running += gained - lost
        total += running
        last[c] = (i, p1)
    return total
