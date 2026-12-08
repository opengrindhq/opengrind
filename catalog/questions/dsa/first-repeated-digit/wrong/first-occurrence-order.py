def first_repeated_digit(digits: str) -> int:
    # Wrong on purpose: returns the repeated digit whose first appearance is earliest.
    first = {}
    for i, ch in enumerate(digits):
        first.setdefault(ch, i)
    repeated = [ch for ch in first if digits.count(ch) > 1]
    if not repeated:
        return -1
    return int(min(repeated, key=lambda ch: first[ch]))
