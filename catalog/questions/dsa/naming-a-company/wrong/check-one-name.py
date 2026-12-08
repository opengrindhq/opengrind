def distinct_names(ideas: list[str]) -> int:
    # Wrong on purpose: only checks the first swapped word, forgetting the second.
    names = set(ideas)
    count = 0
    for a in ideas:
        for b in ideas:
            if a[0] == b[0]:
                continue
            if b[0] + a[1:] not in names:
                count += 1
    return count
