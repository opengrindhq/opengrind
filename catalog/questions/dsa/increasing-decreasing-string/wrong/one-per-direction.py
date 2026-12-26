def sort_string(s):
    # Wrong on purpose: takes one smallest and one largest character at a time, never walking the letters.
    rest = sorted(s)
    result = []
    while rest:
        letter = rest.pop(0)
        result.append(letter)
        if rest:
            letter = rest.pop()
            result.append(letter)
    return "".join(result)
