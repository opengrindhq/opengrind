def total_numbers(digits: list[int]) -> int:
    # Wrong on purpose: checks that each digit appears in the list, never how many copies it has.
    present = set(digits)
    count = 0
    for number in range(100, 1000, 2):
        if all(d in present for d in (number // 100, number // 10 % 10, number % 10)):
            count += 1
    return count
