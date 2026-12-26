def first_palindrome(words: list[str]) -> str:
    # Wrong on purpose: it goes on after the first palindrome, so the last palindrome is returned.
    found = ""
    for word in words:
        if word == word[::-1]:
            found = word
    return found
