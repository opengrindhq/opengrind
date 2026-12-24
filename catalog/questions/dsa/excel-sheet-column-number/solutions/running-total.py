def title_to_number(column_title):
    total = 0
    for i, ch in enumerate(column_title):
        value = ord(ch) - ord("A") + 1  # A is 1, Z is 26
        before = total * 26  # the columns in the full rows of 26 above this one
        total = before + value
    return total
