def make_smallest_palindrome(s: str) -> str:
    letters = "abcdefghijklmnopqrstuvwxyz"
    chars = list(s)
    n = len(chars)
    for i in range(n // 2):
        j = n - 1 - i
        left, right = chars[i], chars[j]
        costs = []
        for letter in letters:
            costs.append((letter != left) + (letter != right))
        fewest = min(costs)
        pick = costs.index(fewest)
        chars[i] = chars[j] = letters[pick]
    return "".join(chars)
