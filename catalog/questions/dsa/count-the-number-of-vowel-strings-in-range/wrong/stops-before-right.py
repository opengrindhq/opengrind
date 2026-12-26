def vowel_strings(words, left, right):
    # Wrong on purpose: the loop stops one word before right.
    vowels = "aeiou"
    count = 0
    for i in range(left, right):
        word = words[i]
        first = word[0]
        last = word[-1]
        if first in vowels and last in vowels:
            count += 1
    return count
