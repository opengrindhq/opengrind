def count_consistent_strings(allowed, words):
    return sum(1 for word in words if any(ch in allowed for ch in word))
