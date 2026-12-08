def count_characters(words, chars):
    # Wrong on purpose: needs each word to use exactly the letters of chars, so spare letters rule it out.
    target = sorted(chars)
    return sum(len(word) for word in words if sorted(word) == target)
