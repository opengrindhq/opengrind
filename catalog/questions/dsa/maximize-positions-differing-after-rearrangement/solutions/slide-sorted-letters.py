def max_differing_positions(s: str) -> int:
    row = sorted(s)
    n = len(row)

    # The longest block of equal letters says how far to slide.
    top = 0
    block = 0
    for i in range(n):
        if i > 0 and row[i] == row[i - 1]:
            block += 1
        else:
            block = 1
        top = max(top, block)

    changed = 0
    for i in range(n):
        source = (i + top) % n
        old_letter = row[i]
        new_letter = row[source]
        if new_letter != old_letter:
            changed += 1
    return changed
