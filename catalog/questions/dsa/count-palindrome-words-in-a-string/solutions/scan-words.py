def count_palindrome_words(s: str) -> int:
    count = 0
    i, n = 0, len(s)
    while i < n:
        if s[i].isspace():
            i += 1
            continue
        start = i
        while i < n and not s[i].isspace():
            i += 1
        end = i - 1
        left, right = start, end
        is_pal = True
        while left < right:
            first, last = s[left].lower(), s[right].lower()
            if first != last:
                is_pal = False
                break
            left += 1
            right -= 1
        if is_pal:
            count += 1
    return count
