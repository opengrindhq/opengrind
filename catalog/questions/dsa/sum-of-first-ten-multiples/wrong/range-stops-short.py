def sum_first_ten_multiples(n: int) -> int:
    # Wrong on purpose: stops at the first multiple above 1000, which drops at least the tenth multiple when n is above 100.
    total = 0
    for i in range(1, 11):
        multiple = n * i
        if multiple > 1000:
            break
        total += multiple
    return total
