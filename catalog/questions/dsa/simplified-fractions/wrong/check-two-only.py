def simplified_fractions(n):
    result = []
    for denominator in range(2, n + 1):
        for numerator in range(1, denominator):
            # Only checks for the factor 2.
            if not (numerator % 2 == 0 and denominator % 2 == 0):
                result.append(f"{numerator}/{denominator}")
    return result
