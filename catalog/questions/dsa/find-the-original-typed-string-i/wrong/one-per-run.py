def possible_string_count(word):
    runs_with_repeats = 0
    for i in range(len(word)):
        if i > 0 and word[i] == word[i - 1] and (i < 2 or word[i - 2] != word[i]):
            runs_with_repeats += 1
    return 1 + runs_with_repeats
