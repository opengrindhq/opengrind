def find_products_of_elements(queries: list[list[int]]) -> list[int]:
    answer = []
    for start, end, mod in queries:
        # Write out the big sequence one number at a time until the end position is reached.
        product = 1 % mod
        position = 0
        number = 1
        while position <= end:
            rest = number  # the part of the number whose powers are still to be written
            while rest > 0:
                entry = rest & -rest  # its smallest power
                if start <= position <= end:
                    product = product * entry % mod
                position += 1
                rest -= entry
            number += 1
        answer.append(product)
    return answer
