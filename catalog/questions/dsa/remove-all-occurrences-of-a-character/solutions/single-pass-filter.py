def remove_all_occurrences(s: str, x: str) -> str:
    return ''.join(ch for ch in s if ch != x)
