def can_convert_within(a: str, b: str, k: int) -> bool:
    now = b
    changes = 0
    while now != a:
        i = 0
        while now[i] == a[i]:
            i += 1
        now = now[:i] + a[i] + now[i + 1:]
        changes += 1
    return changes <= k
