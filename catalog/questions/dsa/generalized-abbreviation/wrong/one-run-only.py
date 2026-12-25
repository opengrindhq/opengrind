def generate_abbreviations(word):
    # Wrong on purpose: each form replaces at most one run of letters.
    n = len(word)
    result = [word]
    for start in range(n):
        for end in range(start + 1, n + 1):
            replaced = word[start:end]
            length = end - start
            form = word[:start] + str(length) + word[end:]
            result.append(form)
    return result
