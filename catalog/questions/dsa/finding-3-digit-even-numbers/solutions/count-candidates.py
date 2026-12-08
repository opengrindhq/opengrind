def find_even_numbers(digits: list[int]) -> list[int]:
    supply = [0] * 10
    for d in digits:
        supply[d] += 1
    result = []
    # Starting at 100 and stepping by 2 keeps the candidates even, with no leading zero, and in order.
    for number in range(100, 1000, 2):
        need = [0] * 10
        for place in (number // 100, number // 10 % 10, number % 10):
            need[place] += 1
        if all(need[d] <= supply[d] for d in range(10)):
            result.append(number)
    return result
