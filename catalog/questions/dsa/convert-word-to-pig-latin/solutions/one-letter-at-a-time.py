def convert_word(word: str) -> str:
    start = 0
    while start < len(word) and not word[start].isalpha():
        start += 1
    end = len(word)
    while end > start and not word[end - 1].isalpha():
        end -= 1
    core = word[start:end]
    turned = core
    moved = 0
    while moved < len(turned) and turned[0].lower() not in "aeiou":
        turned = turned[1:] + turned[0]
        moved += 1
    suffix = "way" if moved == 0 else "ay"
    answer = word[:start] + turned + suffix + word[end:]
    return answer
