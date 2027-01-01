def count_occurrences(parent: str, sub: str) -> int:
    # Wrong on purpose: this is what the built-in p.count(s) does. It resumes after each match, so overlapping matches are missed.
    p = parent.lower()
    s = sub.lower()
    m = len(s)
    count = 0
    start = 0
    while start + m <= len(p):
        if p[start:start + m] == s:
            count += 1
            start += m
        else:
            start += 1
    return count
