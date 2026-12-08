# Many strings are right, so an answer is judged by its length and by whether it holds every code.
DIGITS = "0123456789"


def check(args, expected, actual) -> bool:
    n, k = args["n"], args["k"]
    if not isinstance(actual, str):
        return False
    if any(c not in DIGITS or int(c) >= k for c in actual):
        return False
    # Each of the k ** n codes needs its own window, and the windows of a string of this length are k ** n + n - 1 in all.
    if len(actual) != k ** n + n - 1:
        return False
    codes = {actual[i:i + n] for i in range(len(actual) - n + 1)}
    return len(codes) == k ** n
