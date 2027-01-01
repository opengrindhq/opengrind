def convert_word(word: str) -> str:
    # Wrong on purpose: a word with no vowel is left alone and gets way.
    start = 0
    while start < len(word) and not word[start].isalpha():
        start += 1
    end = len(word)
    while end > start and not word[end - 1].isalpha():
        end -= 1
    core = word[start:end]
    i = 0
    while i < len(core):
        letter = core[i]
        if letter.lower() in "aeiou":
            break
        i += 1
    if i == len(core):
        i = 0
    suffix = "way" if i == 0 else "ay"
    front = core[:i]
    rest = core[i:]
    answer = word[:start] + rest + front + suffix + word[end:]
    return answer
