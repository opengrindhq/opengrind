def find_words(words):
    # Wrong on purpose: only compares the first and last letters.
    rows = ["qwertyuiop", "asdfghjkl", "zxcvbnm"]

    def row_of(letter):
        return next(i for i, row in enumerate(rows) if letter.lower() in row)

    return [word for word in words if row_of(word[0]) == row_of(word[-1])]
