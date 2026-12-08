def convert_word(word: str) -> str:
    # Wrong on purpose: only lowercase vowels count, so a capital vowel is taken for a consonant.
    start = 0
    while start < len(word) and not word[start].isalpha():
        start += 1
    end = len(word)
    while end > start and not word[end - 1].isalpha():
        end -= 1
    core = word[start:end]
    i = 0
    while i < len(core) and core[i] not in "aeiou":
        i += 1
    suffix = "way" if i == 0 else "ay"
    return word[:start] + core[i:] + core[:i] + suffix + word[end:]
