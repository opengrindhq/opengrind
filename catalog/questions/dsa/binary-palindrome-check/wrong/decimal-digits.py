def is_binary_palindrome(n: int) -> bool:
    # Wrong on purpose: checks the decimal digits instead of the binary form.
    text = str(n)
    return text == text[::-1]
