def percentage_letter(s, letter):
    # Wrong on purpose: a decimal division can land just under a whole number, and int() cuts it down.
    return int(s.count(letter) / len(s) * 100)
