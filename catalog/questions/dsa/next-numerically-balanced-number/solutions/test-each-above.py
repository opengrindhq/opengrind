def next_balanced_number(n: int) -> int:
    x = n + 1
    while True:
        s = str(x)
        if all(s.count(d) == int(d) for d in set(s)):
            return x
        x += 1
