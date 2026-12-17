def is_palindrome(s):
    cleaned = []
    for ch in s:
        if ch.isalnum():
            cleaned.append(ch.lower())
    backwards = cleaned[::-1]
    return cleaned == backwards
