def count_by_class(text):
    letters = digits = spaces = 0
    for ch in text:
        if ch == "$":
            break
        if "a" <= ch <= "z":
            letters += 1
        elif "0" <= ch <= "9":
            digits += 1
        elif ch in " \t\n":
            spaces += 1
    return [letters, digits, spaces]
