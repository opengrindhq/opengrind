def custom_sort_string(order: str, s: str) -> str:
    # Wrong on purpose: reads the order backwards, so the last letter of order comes first.
    rank = {c: i for i, c in enumerate(reversed(order))}
    return "".join(sorted(s, key=lambda c: rank.get(c, len(order))))
