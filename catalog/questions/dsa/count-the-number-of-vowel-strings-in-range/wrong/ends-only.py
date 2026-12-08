def vowel_strings(words, left, right):
    # Wrong on purpose: only the last letter is checked.
    count = 0
    for i in range(left, right + 1):
        if words[i][-1] in "aeiou":
            count += 1
    return count
