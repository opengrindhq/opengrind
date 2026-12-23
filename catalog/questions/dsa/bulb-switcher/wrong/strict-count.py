def bulb_switch(n):
    # Wrong on purpose: the loop stops before a square equal to n is counted.
    count = 0
    i = 1
    square = i * i
    while square < n:
        count += 1
        i += 1
        square = i * i
    return count
