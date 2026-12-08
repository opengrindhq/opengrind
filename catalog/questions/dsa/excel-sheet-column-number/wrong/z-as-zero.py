def title_to_number(column_title):
    # Wrong on purpose: each letter's digit is taken modulo 26, so Z counts as 0.
    total = 0
    for ch in column_title:
        total = total * 26 + (ord(ch) - ord("A") + 1) % 26
    return total
