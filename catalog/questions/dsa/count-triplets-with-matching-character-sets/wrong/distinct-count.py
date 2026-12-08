def count_matching_triplets(s: str) -> int:
    # Wrong on purpose: compares how many different letters each piece has, not which letters.
    n = len(s)
    total = 0
    for j in range(n - 1):
        for i in range(j + 1):
            left = len(set(s[i:j + 1]))
            for k in range(j + 1, n):
                if left == len(set(s[j + 1:k + 1])):
                    total += 1
    return total
