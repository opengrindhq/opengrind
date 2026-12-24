def longest_palindrome(s: str) -> int:
    letters = sorted(s)
    total = 0
    has_odd = False
    i = 0
    while i < len(letters):
        letter = letters[i]
        j = i
        while j < len(letters) and letters[j] == letter:
            j += 1
        count = j - i
        spare = count % 2  # 1 when one copy is left without a partner
        used = count - spare
        total += used
        if spare == 1:
            has_odd = True
        i = j
    return total + 1 if has_odd else total
