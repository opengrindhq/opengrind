def is_palindrome(x: int) -> bool:
    text = str(x)
    return text == text[::-1]
