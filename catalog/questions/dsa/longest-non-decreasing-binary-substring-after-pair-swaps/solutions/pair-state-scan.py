def longest_sorted_substring(s: str) -> int:
    zeros = 0  # longest run that ends here in a 0, so all of it is 0s
    ones = 0   # longest run that ends here in a 1
    best = 0
    for i in range(0, len(s), 2):
        a, b = s[i], s[i + 1]
        if a != b:
            inside = max(zeros, ones) + 1  # use it as 10 and stop after the 1
            best = max(best, inside)
            zeros, ones = 1, zeros + 2
        elif a == '0':
            zeros, ones = zeros + 2, 0
        else:
            zeros, ones = 0, max(zeros, ones) + 2
        best = max(best, zeros, ones)
    return best
