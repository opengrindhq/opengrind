def count_occurrences(parent: str, sub: str) -> int:
    p = parent.lower()
    s = sub.lower()
    count = 0
    for i in range(len(p) - len(s) + 1):
        if p.startswith(s, i):
            count += 1
    return count
