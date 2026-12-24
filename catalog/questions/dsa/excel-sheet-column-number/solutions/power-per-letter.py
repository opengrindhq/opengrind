def title_to_number(column_title):
    total = 0
    n = len(column_title)
    for i, ch in enumerate(column_title):
        value = ord(ch) - ord("A") + 1  # A is 1, Z is 26
        place = 26 ** (n - 1 - i)  # 1 for the last letter, 26 times more for each place to its left
        part = value * place
        total += part
    return total
