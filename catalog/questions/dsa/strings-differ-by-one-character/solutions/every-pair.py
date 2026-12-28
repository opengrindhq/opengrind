def has_one_char_difference(strings: list[str]) -> bool:
    unique = list(dict.fromkeys(strings))
    for a in range(len(unique)):
        for b in range(a + 1, len(unique)):
            first, second = unique[a], unique[b]
            differences = sum(x != y for x, y in zip(first, second))
            if differences == 1:
                return True
    return False
