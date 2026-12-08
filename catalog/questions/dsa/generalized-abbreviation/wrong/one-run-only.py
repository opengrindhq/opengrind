def generate_abbreviations(word):
    # Wrong on purpose: each form replaces at most one run of letters.
    n = len(word)
    result = [word]
    for start in range(n):
        for end in range(start + 1, n + 1):
            result.append(word[:start] + str(end - start) + word[end:])
    return result
