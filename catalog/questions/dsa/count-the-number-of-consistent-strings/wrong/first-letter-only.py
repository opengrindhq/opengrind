def count_consistent_strings(allowed, words):
    return sum(1 for word in words if word[0] in allowed)
