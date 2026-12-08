def title_to_number(column_title):
    # Wrong on purpose: each letter counts once, with no place value.
    return sum(ord(ch) - ord("A") + 1 for ch in column_title)
