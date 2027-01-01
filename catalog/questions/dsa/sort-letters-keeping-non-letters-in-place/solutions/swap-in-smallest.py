def sort_letters(s: str) -> str:
    chars = list(s)
    for i in range(len(chars)):
        if is_letter(chars[i]):
            # Find the smallest letter from here on. Uppercase letters have smaller codes.
            smallest = i
            for j in range(i + 1, len(chars)):
                if is_letter(chars[j]) and chars[j] < chars[smallest]:
                    smallest = j
            chars[i], chars[smallest] = chars[smallest], chars[i]
    return "".join(chars)


def is_letter(c: str) -> bool:
    return "A" <= c <= "Z" or "a" <= c <= "z"
