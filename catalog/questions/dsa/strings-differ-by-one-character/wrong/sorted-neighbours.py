def has_one_char_difference(strings: list[str]) -> bool:
    # Wrong on purpose: only neighbours in sorted order are compared.
    ordered = sorted(strings)
    for a, b in zip(ordered, ordered[1:]):
        if sum(x != y for x, y in zip(a, b)) == 1:
            return True
    return False
