def vowel_strings(words, left, right):
    # Wrong on purpose: only the letter a word ends with is tested.
    vowels = "aeiou"
    count = 0
    for i in range(left, right + 1):
        word = words[i]
        last = word[-1]
        if last in vowels:
            count += 1
    return count
