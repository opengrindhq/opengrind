def has_one_char_difference(strings: list[str]) -> bool:
    seen = set()
    for s in set(strings):
        for i in range(len(s)):
            key = (i, s[:i] + s[i + 1:])
            if key in seen:
                return True
            seen.add(key)
    return False
