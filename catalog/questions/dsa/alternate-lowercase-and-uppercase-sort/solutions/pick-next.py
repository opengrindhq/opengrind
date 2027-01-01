def smallest_left(s: str, used: list[bool], want_lower: bool) -> int:
    # The position of the smallest unused letter of one case, or -1 if there is none.
    best = -1
    for j in range(len(s)):
        is_lower = 'a' <= s[j] <= 'z'
        if used[j] or is_lower != want_lower:
            continue
        if best == -1 or s[j] < s[best]:
            best = j
    return best


def sort_alternating(s: str) -> str:
    used = [False] * len(s)
    out = []
    for place in range(len(s)):
        want_lower = place % 2 == 0
        wanted = smallest_left(s, used, want_lower)
        # No letter of the wanted case is left, so take one of the other case.
        pick = wanted if wanted != -1 else smallest_left(s, used, not want_lower)
        used[pick] = True
        out.append(s[pick])
    return ''.join(out)
