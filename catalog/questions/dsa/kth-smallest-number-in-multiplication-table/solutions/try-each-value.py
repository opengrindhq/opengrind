def find_kth_number(m, n, k):
    value = 1
    while True:
        at_most = 0
        for i in range(1, m + 1):
            at_most += min(n, value // i)
        if at_most >= k:
            return value
        value += 1
