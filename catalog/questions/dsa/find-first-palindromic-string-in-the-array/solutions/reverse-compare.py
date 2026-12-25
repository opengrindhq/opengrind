def first_palindrome(words: list[str]) -> str:
    for word in words:
        backwards = word[::-1]
        if word == backwards:
            return word
    return ""
