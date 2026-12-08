def generate_parenthesis(n):
    # Wrong on purpose: only wraps a smaller answer or puts a pair before or after it.
    strings = {"()"}
    for _ in range(n - 1):
        strings = {t for s in strings for t in ("(" + s + ")", "()" + s, s + "()")}
    return list(strings)
