def minimum_perimeter(needed_apples):
    half = 0  # the plot's half-width: its side is 2 * half
    total = 0
    while total < needed_apples:
        half += 1
        ring = 12 * half * half  # four sides, each with 3 * half * half apples
        total += ring
    return 8 * half
