def is_strictly_palindromic(n: int) -> bool:
    # From 5 up, n in base n - 2 has the digits 1 and 2, which is not a palindrome.
    # The only base for n = 4 is 2, and 100 is not a palindrome either.
    return False
