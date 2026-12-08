def get_max_repetitions(s1: str, n1: int, s2: str, n2: int) -> int:
    # Wrong on purpose: each copy of s1 is searched alone, so a match that crosses from one copy into the next is lost.
    completed = 0
    for _ in range(n1):
        pos = 0
        for ch in s1:
            if ch == s2[pos]:
                pos += 1
                if pos == len(s2):
                    completed += 1
                    pos = 0
    return completed // n2
