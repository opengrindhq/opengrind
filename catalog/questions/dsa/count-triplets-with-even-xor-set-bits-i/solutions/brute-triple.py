def count_even_xor_triplets(a: list[int], b: list[int], c: list[int]) -> int:
    total = 0
    for x in a:
        for y in b:
            for z in c:
                xor = x ^ y ^ z
                ones = bin(xor).count("1")
                if ones % 2 == 0:
                    total += 1
    return total
