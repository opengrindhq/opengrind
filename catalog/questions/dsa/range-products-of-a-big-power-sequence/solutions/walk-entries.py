def find_products_of_elements(queries: list[list[int]]) -> list[int]:
    answer = []
    for start, end, mod in queries:
        # Write out the big sequence one number at a time until the end position is reached.
        product = 1 % mod
        position = 0
        number = 1
        while position <= end:
            powers = [1 << bit for bit in range(number.bit_length()) if number >> bit & 1]
            for entry in powers:
                if start <= position <= end:
                    product = product * entry % mod
                position += 1
            number += 1
        answer.append(product)
    return answer
