def percentage_letter(s, letter):
    matches = 0
    for ch in s:
        if ch == letter:
            matches += 1
    scaled = matches * 100
    percentage = scaled // len(s)
    return percentage
