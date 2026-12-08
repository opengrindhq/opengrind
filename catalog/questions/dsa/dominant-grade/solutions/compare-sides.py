def dominant_grade(grades: str) -> str:
    high = [g for g in grades if g in 'ABC']
    low = [g for g in grades if g in 'DEF']
    if len(high) > len(low):
        return min(high)
    if len(low) > len(high):
        return min(low)
    return min(grades)
