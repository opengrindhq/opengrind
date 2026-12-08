def can_transform(start: str, result: str) -> bool:
    # Wrong on purpose: only compares how many of each letter there are.
    return sorted(start) == sorted(result)
