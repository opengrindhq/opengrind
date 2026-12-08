def first_palindrome(words: list[str]) -> str:
    # Wrong on purpose: the loop keeps going after a match, so the last palindrome wins.
    found = ""
    for word in words:
        if word == word[::-1]:
            found = word
    return found
