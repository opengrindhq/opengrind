def percentage_letter(s, letter):
    # Wrong on purpose: it keeps the share as a decimal, which can be stored a tiny bit too low, then rounds it down.
    return int(s.count(letter) / len(s) * 100)
