def generate_palindromes(s):
    counts = {}
    for ch in s:
        counts[ch] = counts.get(ch, 0) + 1
    half = {}
    middle = ""
    odd = 0
    for ch, count in counts.items():
        pairs = count // 2
        half[ch] = pairs
        if count % 2 == 1:
            odd += 1
            middle = ch
    result = []
    if odd > 1:
        return result
    letters = sorted(half)
    target = len(s) // 2
    left = []

    def build():
        if len(left) == target:
            right = left[::-1]
            palindrome = "".join(left) + middle + "".join(right)
            result.append(palindrome)
            return
        choices = [ch for ch in letters if half[ch] > 0]
        for ch in choices:
            half[ch] -= 1
            left.append(ch)
            build()
            left.pop()
            half[ch] += 1

    build()
    return result
