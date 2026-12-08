def is_happy(n):
    # Wrong on purpose: a smaller sum is taken as a sign of happiness.
    if n == 1:
        return True
    return sum(int(d) ** 2 for d in str(n)) < n
