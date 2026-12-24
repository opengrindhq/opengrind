def compare_version(version1: str, version2: str) -> int:
    parts1 = version1.split(".")
    parts2 = version2.split(".")
    a = [int(part) for part in parts1]
    b = [int(part) for part in parts2]
    size = max(len(a), len(b))
    a += [0] * (size - len(a))
    b += [0] * (size - len(b))
    for x, y in zip(a, b):
        if x != y:
            return -1 if x < y else 1
    return 0
