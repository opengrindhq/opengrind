def first_palindrome(words: list[str]) -> str:
    # Wrong on purpose: only the two end letters are compared.
    for word in words:
        if word[0] == word[-1]:
            return word
    return ""
