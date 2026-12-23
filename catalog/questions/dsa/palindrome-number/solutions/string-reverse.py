def is_palindrome(x: int) -> bool:
    text = str(x)
    backwards = text[::-1]
    return text == backwards
