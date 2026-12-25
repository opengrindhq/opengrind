def integer_replacement(n):
    m = n
    steps = 0
    while m > 1:
        if m % 2 == 0:
            m //= 2
        else:
            # A halving always follows. Going down lands on low, going up on high.
            low = m // 2
            high = low + 1
            if m == 3 or high % 2 == 1:
                m -= 1
            else:
                m += 1
        steps += 1
    return steps
