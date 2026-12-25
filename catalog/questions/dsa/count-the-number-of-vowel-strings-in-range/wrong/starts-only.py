def vowel_strings(words, left, right):
    # Wrong on purpose: only the letter a word starts with is tested.
    vowels = "aeiou"
    count = 0
    for i in range(left, right + 1):
        word = words[i]
        first = word[0]
        if first in vowels:
            count += 1
    return count
