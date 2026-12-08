def smallest_number(pattern: str) -> str:
    n = len(pattern) + 1
    used = [False] * (n + 1)
    chosen = []

    def place(pos):
        if pos == n:
            return True
        for d in range(1, n + 1):
            if used[d]:
                continue
            if pos > 0:
                last = chosen[-1]
                if pattern[pos - 1] == "I" and not last < d:
                    continue
                if pattern[pos - 1] == "D" and not last > d:
                    continue
            used[d] = True
            chosen.append(d)
            if place(pos + 1):
                return True
            chosen.pop()
            used[d] = False
        return False

    place(0)
    return "".join(str(d) for d in chosen)
