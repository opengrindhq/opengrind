def find_even_numbers(digits: list[int]) -> list[int]:
    # Wrong on purpose: only checks that each digit appears somewhere, never how many times.
    present = set(digits)
    result = []
    for number in range(100, 1000, 2):
        places = [number // 100, number // 10 % 10, number % 10]
        if all(p in present for p in places):
            result.append(number)
    return result
