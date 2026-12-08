from collections import Counter


def custom_sort_string(order: str, s: str) -> str:
    counts = Counter(s)
    in_order = set(order)
    head = "".join(c * counts[c] for c in order)
    rest = "".join(c for c in s if c not in in_order)
    return head + rest
