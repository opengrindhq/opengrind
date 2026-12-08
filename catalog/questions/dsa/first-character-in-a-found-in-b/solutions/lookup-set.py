def first_shared_index(a: str, b: str) -> int:
    seen = set(b)
    for i, ch in enumerate(a):
        if ch in seen:
            return i
    return -1
