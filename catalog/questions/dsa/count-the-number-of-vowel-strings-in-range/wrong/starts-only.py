def vowel_strings(words, left, right):
    # Wrong on purpose: only the first letter is checked.
    count = 0
    for i in range(left, right + 1):
        if words[i][0] in "aeiou":
            count += 1
    return count
