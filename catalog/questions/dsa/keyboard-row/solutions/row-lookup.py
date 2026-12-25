def find_words(words):
    rows = ["qwertyuiop", "asdfghjkl", "zxcvbnm"]
    row_of = {}
    for number, row in enumerate(rows):
        for letter in row:
            row_of[letter] = number

    result = []
    for word in words:
        lower = word.lower()
        rows_used = {row_of[letter] for letter in lower}
        if len(rows_used) == 1:
            result.append(word)
    return result
