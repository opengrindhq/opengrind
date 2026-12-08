def min_changes(s: str) -> int:
    return min(s.count("0"), s.count("1"))
