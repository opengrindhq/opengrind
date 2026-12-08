def compare_version(version1: str, version2: str) -> int:
    # Wrong on purpose: compares the revisions as text, so "10" comes before "9".
    a = version1.split(".")
    b = version2.split(".")
    size = max(len(a), len(b))
    a += ["0"] * (size - len(a))
    b += ["0"] * (size - len(b))
    if a == b:
        return 0
    return -1 if a < b else 1
