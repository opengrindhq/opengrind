def percentage_letter(s, letter):
    # Wrong on purpose: it divides before it multiplies, so every share below 1 is cut to 0.
    matches = 0
    for ch in s:
        if ch == letter:
            matches += 1
    share = matches // len(s)
    percentage = share * 100
    return percentage
