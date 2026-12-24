def is_fibonacci(n: int) -> bool:
    term, following = 0, 1
    while term < n:
        term, following = following, term + following
    return term == n
