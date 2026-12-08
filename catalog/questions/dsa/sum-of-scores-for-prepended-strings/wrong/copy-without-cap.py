def sum_scores(s):
    # Wrong on purpose: a copied score is trusted even when it reaches past the right edge of the known window.
    n = len(s)
    z = [0] * n
    z[0] = n
    left = right = 0
    for i in range(1, n):
        if i < right:
            z[i] = z[i - left]
        while i + z[i] < n and s[z[i]] == s[i + z[i]]:
            z[i] += 1
        if i + z[i] > right:
            left, right = i, i + z[i]
    return sum(z)
