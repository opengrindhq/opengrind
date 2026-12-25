def reverse_only_letters(s: str) -> str:
    # Wrong on purpose: upper-case letters are treated as symbols and never move.
    chars = list(s)
    left, right = 0, len(chars) - 1
    while left < right:
        first, last = chars[left], chars[right]
        if not ("a" <= first <= "z"):
            left += 1
        elif not ("a" <= last <= "z"):
            right -= 1
        else:
            chars[left], chars[right] = last, first
            left += 1
            right -= 1
    return "".join(chars)
