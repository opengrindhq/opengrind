def dominant_grade(grades):
    high = low = 0
    best_high = best_low = best_all = 'Z'  # Z: none yet, it comes after every grade
    for g in grades:
        if g < best_all:
            best_all = g
        if g <= 'C':
            high += 1
            if g < best_high:
                best_high = g
        else:
            low += 1
            if g < best_low:
                best_low = g
    if high > low:
        return best_high
    if low > high:
        return best_low
    return best_all
