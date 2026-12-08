def minimum_one_bit_operations(n):
    answer = 0
    while n:
        answer ^= n
        n >>= 1
    return answer
