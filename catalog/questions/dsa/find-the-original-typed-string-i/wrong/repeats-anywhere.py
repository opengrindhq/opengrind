def possible_string_count(word):
    return 1 + len(word) - len(set(word))
