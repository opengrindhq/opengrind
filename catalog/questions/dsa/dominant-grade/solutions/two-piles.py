def dominant_grade(grades):
    high = []
    low = []
    for g in grades:
        if g <= 'C':
            high.append(g)
        else:
            low.append(g)
    if len(high) > len(low):
        return min(high)
    if len(low) > len(high):
        return min(low)
    return min(grades)
