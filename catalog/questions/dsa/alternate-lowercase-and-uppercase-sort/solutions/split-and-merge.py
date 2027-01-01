def split_and_sort(s: str, low: list[str], up: list[str]) -> None:
    for c in s:
        if 'a' <= c <= 'z':
            low.append(c)
        else:
            up.append(c)
    low.sort()
    up.sort()


def sort_alternating(s: str) -> str:
    lower, upper = [], []
    split_and_sort(s, lower, upper)

    out = []
    i = 0
    while i < len(lower) and i < len(upper):
        out.append(lower[i])
        out.append(upper[i])
        i += 1
    # At most one of these two loops runs: one list is already used up.
    while i < len(lower):
        out.append(lower[i])
        i += 1
    while i < len(upper):
        out.append(upper[i])
        i += 1
    return ''.join(out)
