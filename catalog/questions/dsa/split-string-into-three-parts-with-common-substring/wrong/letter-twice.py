def can_split(s: str) -> bool:
    # Wrong on purpose: any letter repeated, even only twice, is treated as enough.
    return len(set(s)) < len(s)
