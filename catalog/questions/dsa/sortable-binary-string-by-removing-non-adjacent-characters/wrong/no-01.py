def is_sortable(s: str) -> bool:
    # Wrong on purpose: any 0 before a 1 is treated as fatal.
    return '01' not in s
