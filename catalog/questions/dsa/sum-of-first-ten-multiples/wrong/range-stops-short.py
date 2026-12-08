def sum_first_ten_multiples(n: int) -> int:
    # Wrong on purpose: stops adding once a multiple passes 1000, which drops the tenth multiple when n is above 100.
    total = 0
    for i in range(1, 11):
        if n * i > 1000:
            break
        total += n * i
    return total
