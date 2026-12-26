def count_consistent_strings(allowed, words):
    return sum(1 for word in words if any(letter in allowed for letter in word))
