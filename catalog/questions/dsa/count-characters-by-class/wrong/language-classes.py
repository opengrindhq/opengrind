def count_by_class(text):
    letters = digits = spaces = 0
    for ch in text:
        if ch == "$":
            break
        if ch.isalpha():
            letters += 1
        elif ch.isdigit():
            digits += 1
        elif ch.isspace():
            spaces += 1
    return [letters, digits, spaces]
