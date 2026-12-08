def reverse_only_letters(s: str) -> str:
    # Wrong on purpose: upper-case letters are treated as symbols and never move.
    chars = list(s)
    left, right = 0, len(chars) - 1
    while left < right:
        if not ("a" <= chars[left] <= "z"):
            left += 1
        elif not ("a" <= chars[right] <= "z"):
            right -= 1
        else:
            chars[left], chars[right] = chars[right], chars[left]
            left += 1
            right -= 1
    return "".join(chars)
