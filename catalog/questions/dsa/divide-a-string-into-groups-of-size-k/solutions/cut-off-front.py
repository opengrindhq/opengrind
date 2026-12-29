def divide_string(s: str, k: int, fill: str) -> list[str]:
    groups = []
    rest = s
    while rest:
        group = rest[:k]
        # Everything after the group is copied into a new string.
        rest = rest[len(group):]
        missing = k - len(group)
        group += fill * missing
        groups.append(group)
    return groups
