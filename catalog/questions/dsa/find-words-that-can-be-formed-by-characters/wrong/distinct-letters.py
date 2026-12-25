def count_characters(words, chars):
    # Wrong on purpose: checks each letter appears somewhere in chars, not how many times.
    seen = set()
    for letter in chars:
        seen.add(letter)
    total = 0
    for word in words:
        spelled = True
        for letter in word:
            if letter not in seen:
                spelled = False
                break
        if spelled:
            total += len(word)
    return total
