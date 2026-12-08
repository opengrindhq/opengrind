def find_words(words):
    # Wrong on purpose: checks the word as typed, against rows written in lower case only.
    rows = ["qwertyuiop", "asdfghjkl", "zxcvbnm"]
    result = []
    for word in words:
        if any(all(letter in row for letter in word) for row in rows):
            result.append(word)
    return result
