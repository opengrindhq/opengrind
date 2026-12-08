def generate_abbreviations(word):
    result = []

    def walk(i, pieces, last_was_number):
        if i == len(word):
            result.append("".join(pieces))
            return
        pieces.append(word[i])
        walk(i + 1, pieces, False)
        pieces.pop()
        if not last_was_number:
            for end in range(i + 1, len(word) + 1):
                pieces.append(str(end - i))
                walk(end, pieces, True)
                pieces.pop()

    walk(0, [], False)
    return result
