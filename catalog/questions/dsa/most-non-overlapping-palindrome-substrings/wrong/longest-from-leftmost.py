def max_palindromes(s, k):
    n = len(s)
    count = 0
    i = 0
    while i < n:
        # Longest palindrome of length k or more that starts at i.
        end = None
        for j in range(n - 1, i + k - 2, -1):
            if s[i:j + 1] == s[i:j + 1][::-1]:
                end = j
                break
        if end is None:
            i += 1
        else:
            count += 1
            i = end + 1
    return count
