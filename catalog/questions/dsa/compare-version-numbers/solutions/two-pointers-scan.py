def _next_revision(text, pos):
    # Reads the number that starts at pos, and returns it with the position just past the dot after it.
    value = 0
    while pos < len(text) and text[pos] != ".":
        digit = int(text[pos])
        value, pos = value * 10 + digit, pos + 1
    return value, pos + 1


def compare_version(version1: str, version2: str) -> int:
    i, j = 0, 0
    while i < len(version1) or j < len(version2):
        a, i = _next_revision(version1, i)
        b, j = _next_revision(version2, j)
        if a != b:
            return -1 if a < b else 1
    return 0
