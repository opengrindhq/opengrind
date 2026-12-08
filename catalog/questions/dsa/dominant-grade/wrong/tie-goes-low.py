def dominant_grade(grades: str) -> str:
    # Wrong on purpose: a tie goes to the low side instead of the highest grade overall.
    high = [g for g in grades if g in 'ABC']
    low = [g for g in grades if g in 'DEF']
    if len(high) > len(low):
        return min(high)
    return min(low)
