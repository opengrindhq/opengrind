def title_to_number(column_title):
    total = 0
    for ch in column_title:
        total = total * 26 + (ord(ch) - ord("A") + 1)
    return total
