def check_partitioning(s: str) -> bool:
    # Wrong on purpose: commit to the shortest palindrome prefix as the first piece.
    n = len(s)
    for i in range(n):
        if s[:i + 1] == s[:i + 1][::-1]:
            rest = s[i + 1:]
            for j in range(1, len(rest)):
                a, b = rest[:j], rest[j:]
                if a == a[::-1] and b == b[::-1]:
                    return True
            return False
    return False
