def get_max_repetitions(s1: str, n1: int, s2: str, n2: int) -> int:
    len2 = len(s2)
    # A place is the index in s2 of the letter needed next. For each place a copy of s1 can start at:
    # the place it ends at, and how many whole s2 it finishes.
    next_pos = [0] * len2
    completed = [0] * len2
    for start in range(len2):
        pos = start
        count = 0
        for ch in s1:
            needed = s2[pos]
            if ch == needed:
                pos += 1
                if pos == len2:
                    pos = 0
                    count += 1
        next_pos[start] = pos
        completed[start] = count
    total = 0
    place = 0
    for copy in range(1, n1 + 1):
        gained = completed[place]
        total += gained
        place = next_pos[place]
    return total // n2
