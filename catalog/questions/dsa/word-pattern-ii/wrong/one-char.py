def word_pattern_match(pattern: str, s: str) -> bool:
    if len(pattern) != len(s):
        return False
    to_char = {}
    used = set()
    for a, b in zip(pattern, s):
        if a in to_char:
            if to_char[a] != b:
                return False
        else:
            if b in used:
                return False
            to_char[a] = b
            used.add(b)
    return True
