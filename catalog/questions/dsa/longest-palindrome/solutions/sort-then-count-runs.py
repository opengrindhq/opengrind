def longest_palindrome(s: str) -> int:
    letters = sorted(s)
    total = 0
    has_odd = False
    i = 0
    while i < len(letters):
        j = i
        while j < len(letters) and letters[j] == letters[i]:
            j += 1
        count = j - i
        total += count - count % 2
        has_odd = has_odd or count % 2 == 1
        i = j
    return total + 1 if has_odd else total
