def bulb_switch(n):
    # Wrong on purpose: the loop stops before a square equal to n is counted.
    count = 0
    i = 1
    while i * i < n:
        count += 1
        i += 1
    return count
