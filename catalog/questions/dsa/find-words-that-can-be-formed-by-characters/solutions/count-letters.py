def count_characters(words, chars):
    available = {}
    for letter in chars:
        available[letter] = available.get(letter, 0) + 1
    total = 0
    for word in words:
        needed = {}
        for letter in word:
            needed[letter] = needed.get(letter, 0) + 1
        if all(available.get(letter, 0) >= count for letter, count in needed.items()):
            total += len(word)
    return total
