def distinct_names(ideas: list[str]) -> int:
    # Try every ordered pair and check both swapped words against the list.
    names = set(ideas)
    count = 0
    for i, a in enumerate(ideas):
        for j, b in enumerate(ideas):
            if i == j:
                continue
            swapped_a = b[0] + a[1:]
            swapped_b = a[0] + b[1:]
            if swapped_a not in names and swapped_b not in names:
                count += 1
    return count
