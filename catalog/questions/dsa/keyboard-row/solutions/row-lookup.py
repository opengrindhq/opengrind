ROW_OF = {}
for index, row in enumerate(["qwertyuiop", "asdfghjkl", "zxcvbnm"]):
    for letter in row:
        ROW_OF[letter] = index


def find_words(words):
    result = []
    for word in words:
        rows = {ROW_OF[letter] for letter in word.lower()}
        if len(rows) == 1:
            result.append(word)
    return result
