def title_to_number(column_title):
    total = 0
    n = len(column_title)
    for i, ch in enumerate(column_title):
        place = 26 ** (n - 1 - i)
        total += (ord(ch) - ord("A") + 1) * place
    return total
