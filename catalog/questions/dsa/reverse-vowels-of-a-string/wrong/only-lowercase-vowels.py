def reverse_vowels(s: str) -> str:
    # Wrong on purpose: only lower-case vowels are treated as vowels.
    chars = list(s)
    vowels = set("aeiou")
    l, r = 0, len(chars) - 1
    while l < r:
        while l < r and chars[l] not in vowels:
            l += 1
        while l < r and chars[r] not in vowels:
            r -= 1
        if l < r:
            chars[l], chars[r] = chars[r], chars[l]
            l += 1
            r -= 1
    return "".join(chars)
