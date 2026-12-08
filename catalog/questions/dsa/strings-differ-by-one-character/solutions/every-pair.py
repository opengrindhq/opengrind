def has_one_char_difference(strings: list[str]) -> bool:
    unique = list(set(strings))
    for a in range(len(unique)):
        for b in range(a + 1, len(unique)):
            differences = sum(x != y for x, y in zip(unique[a], unique[b]))
            if differences == 1:
                return True
    return False
