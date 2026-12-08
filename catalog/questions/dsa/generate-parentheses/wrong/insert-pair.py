def generate_parenthesis(n):
    # Wrong on purpose: a pair goes in at every position, and repeats are never removed.
    strings = ["()"]
    for _ in range(n - 1):
        strings = [s[:i] + "()" + s[i:] for s in strings for i in range(len(s) + 1)]
    return strings
