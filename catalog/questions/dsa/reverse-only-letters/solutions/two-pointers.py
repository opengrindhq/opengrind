def reverse_only_letters(s: str) -> str:
    chars = list(s)
    left, right = 0, len(chars) - 1
    while left < right:
        first, last = chars[left], chars[right]
        if not first.isalpha():
            left += 1
        elif not last.isalpha():
            right -= 1
        else:
            chars[left], chars[right] = last, first
            left += 1
            right -= 1
    return "".join(chars)
