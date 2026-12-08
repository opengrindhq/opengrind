def find_products_of_elements(queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: each number's power list is read from the largest power down.
    answer = []
    for start, end, mod in queries:
        product = 1 % mod
        position = 0
        number = 1
        while position <= end:
            for bit in reversed(range(number.bit_length())):
                if number >> bit & 1:
                    if start <= position <= end:
                        product = product * (1 << bit) % mod
                    position += 1
            number += 1
        answer.append(product)
    return answer
