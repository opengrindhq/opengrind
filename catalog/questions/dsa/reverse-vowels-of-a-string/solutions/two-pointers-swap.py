def reverse_vowels(s: str) -> str:
    chars = list(s)
    vowels = set("aeiouAEIOU")
    left, right = 0, len(chars) - 1
    while left < right:
        while left < right and chars[left] not in vowels:
            left += 1
        while left < right and chars[right] not in vowels:
            right -= 1
        if left < right:
            first, last = chars[left], chars[right]
            chars[left], chars[right] = last, first
            left += 1
            right -= 1
    return "".join(chars)
