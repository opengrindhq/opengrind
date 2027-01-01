def find_even_numbers(digits: list[int]) -> list[int]:
    n = len(digits)
    found = set()
    for i in range(n):
        for j in range(n):
            for k in range(n):
                if i == j or j == k or i == k:
                    continue  # one position can't fill two places
                number = 100 * digits[i] + 10 * digits[j] + digits[k]
                if number >= 100 and number % 2 == 0:
                    found.add(number)
    return sorted(found)
