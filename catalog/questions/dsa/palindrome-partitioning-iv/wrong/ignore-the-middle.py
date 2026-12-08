def check_partitioning(s: str) -> bool:
    # Wrong on purpose: needs a palindromic first piece and last piece, but never checks the middle piece.
    n = len(s)
    for i in range(1, n - 1):
        if s[:i] == s[:i][::-1]:
            for j in range(i + 1, n):
                if s[j:] == s[j:][::-1]:
                    return True
    return False
