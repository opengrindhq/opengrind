def get_max_repetitions(s1: str, n1: int, s2: str, n2: int) -> int:
    len2 = len(s2)
    # For each start position in s2: where one copy of s1 leaves us, and how many whole s2 it finishes.
    next_pos = [0] * len2
    completed = [0] * len2
    for start in range(len2):
        pos = start
        count = 0
        for ch in s1:
            if ch == s2[pos]:
                pos += 1
                if pos == len2:
                    pos = 0
                    count += 1
        next_pos[start] = pos
        completed[start] = count
    total = 0
    pos = 0
    for _ in range(n1):
        total += completed[pos]
        pos = next_pos[pos]
    return total // n2
