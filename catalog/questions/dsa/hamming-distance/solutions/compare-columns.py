def hamming_distance(x, y):
    # Compare the last digits of the two numbers, drop them, and go on until neither number has a 1 left.
    distance = 0
    while x > 0 or y > 0:
        x_digit = x & 1
        y_digit = y & 1
        differs = 1 if x_digit != y_digit else 0
        distance += differs
        x >>= 1
        y >>= 1
    return distance
