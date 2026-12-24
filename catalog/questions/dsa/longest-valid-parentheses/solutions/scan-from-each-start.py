def longest_valid_parentheses(s):
    best = 0
    n = len(s)
    for i in range(n):
        balance = 0
        longest = 0  # the longest balanced piece that starts at i
        for j in range(i, n):
            balance += 1 if s[j] == "(" else -1
            if balance < 0:
                break  # a ')' with no partner: every longer piece from i holds it too
            if balance == 0:
                longest = j - i + 1
        best = max(best, longest)
    return best
