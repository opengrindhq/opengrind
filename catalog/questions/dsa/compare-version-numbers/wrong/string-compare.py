def compare_version(version1: str, version2: str) -> int:
    # Wrong on purpose: compares the revisions as text, so "10" comes before "9".
    a = version1.split(".")
    b = version2.split(".")
    size = max(len(a), len(b))
    a += ["0"] * (size - len(a))
    b += ["0"] * (size - len(b))
    for x, y in zip(a, b):
        if x != y:
            return -1 if x < y else 1
    return 0
