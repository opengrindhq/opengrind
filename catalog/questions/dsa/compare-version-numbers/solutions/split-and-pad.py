def compare_version(version1: str, version2: str) -> int:
    a = [int(part) for part in version1.split(".")]
    b = [int(part) for part in version2.split(".")]
    size = max(len(a), len(b))
    a += [0] * (size - len(a))
    b += [0] * (size - len(b))
    return (a > b) - (a < b)
