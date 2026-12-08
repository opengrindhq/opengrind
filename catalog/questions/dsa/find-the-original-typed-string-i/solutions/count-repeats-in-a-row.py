def possible_string_count(word):
    count = 1
    for i in range(1, len(word)):
        # Each pair of equal neighbors is one spot where a held key could have added a copy.
        if word[i] == word[i - 1]:
            count += 1
    return count
