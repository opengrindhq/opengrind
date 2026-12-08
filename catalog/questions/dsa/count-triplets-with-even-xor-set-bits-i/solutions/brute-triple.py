def count_even_xor_triplets(a: list[int], b: list[int], c: list[int]) -> int:
    total = 0
    for x in a:
        for y in b:
            xy = x ^ y
            for z in c:
                if bin(xy ^ z).count('1') % 2 == 0:
                    total += 1
    return total
