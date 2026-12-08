def has_same_digits(s):
    m = len(s) - 2  # after m rounds, the first final digit is the sum of s[i] * C(m, i)
    pascal5 = [[1, 0, 0, 0, 0], [1, 1, 0, 0, 0], [1, 2, 1, 0, 0], [1, 3, 3, 1, 0], [1, 4, 1, 4, 1]]
    first2 = second2 = first5 = second5 = 0
    for i in range(m + 1):
        x, y = int(s[i]), int(s[i + 1])
        if (i & m) == i:  # C(m, i) is odd exactly when the bits of i are a subset of the bits of m
            first2 += x
            second2 += y
        # Lucas' theorem: C(m, i) mod 5 is the product of C(digit, digit) over the base-5 digits.
        w, a, b = 1, m, i
        while b > 0:
            if b % 5 > a % 5:
                w = 0
                break
            w = w * pascal5[a % 5][b % 5] % 5
            a //= 5
            b //= 5
        first5 += w * x
        second5 += w * y
    return first2 % 2 == second2 % 2 and first5 % 5 == second5 % 5
