def total_numbers(digits: list[int]) -> int:
    available = [0] * 10
    for d in digits:
        available[d] += 1
    count = 0
    for number in range(100, 1000, 2):  # every even three-digit number
        needed = [0] * 10
        for d in (number // 100, number // 10 % 10, number % 10):
            needed[d] += 1
        if all(needed[d] <= available[d] for d in range(10)):
            count += 1
    return count
