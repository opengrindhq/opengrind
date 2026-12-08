def distinct_names(ideas: list[str]) -> int:
    # Wrong on purpose: counts every ordered pair with different first letters, never checking the swapped words.
    count = 0
    for a in ideas:
        for b in ideas:
            if a[0] != b[0]:
                count += 1
    return count
