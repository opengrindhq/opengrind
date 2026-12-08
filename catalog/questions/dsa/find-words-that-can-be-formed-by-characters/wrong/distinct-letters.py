def count_characters(words, chars):
    # Wrong on purpose: checks each letter appears somewhere in chars, not how many times.
    seen = set(chars)
    return sum(len(word) for word in words if all(letter in seen for letter in word))
