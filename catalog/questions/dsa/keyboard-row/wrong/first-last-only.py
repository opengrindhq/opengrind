def find_words(words):
    # Wrong on purpose: only compares the first and last letters.
    rows = ["qwertyuiop", "asdfghjkl", "zxcvbnm"]
    row_of = {letter: number for number, row in enumerate(rows) for letter in row}

    result = []
    for word in words:
        lower = word.lower()
        first = row_of[lower[0]]
        last = row_of[lower[-1]]
        if first == last:
            result.append(word)
    return result
