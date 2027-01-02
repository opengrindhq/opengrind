def largest_of_three(a: int, b: int, c: int) -> int:
    numbers = [a, b, c]
    best = numbers[0]
    for i in range(1, 3):
        if numbers[i] > best:
            best = numbers[i]
    return best
