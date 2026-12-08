def vowel_strings(words, left, right):
    # Wrong on purpose: the loop stops one word before right.
    vowels = "aeiou"
    count = 0
    for i in range(left, right):
        word = words[i]
        if word[0] in vowels and word[-1] in vowels:
            count += 1
    return count
