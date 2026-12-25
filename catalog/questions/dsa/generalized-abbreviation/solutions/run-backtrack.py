def generate_abbreviations(word):
    result = []
    written = []  # the pieces of the form so far, shared by every call

    def walk(i, last_was_number):
        if i == len(word):
            form = "".join(written)
            result.append(form)
            return
        written.append(word[i])  # keep this letter
        walk(i + 1, False)
        written.pop()
        if not last_was_number:  # two numbers in a row would read as one
            for end in range(i + 1, len(word) + 1):
                length = end - i
                written.append(str(length))  # replace the run word[i:end]
                walk(end, True)
                written.pop()

    walk(0, False)
    return result
