def product_queries(n: int, queries: list[list[int]]) -> list[int]:
    MOD = 10**9 + 7
    # Bit i of n is set exactly when 2^i is one of the powers, and they come out in increasing order.
    powers = [1 << i for i in range(n.bit_length()) if (n >> i) & 1]
    answers = []
    for left, right in queries:
        product = 1
        for j in range(left, right + 1):
            power = powers[j]
            product = product * power % MOD
        answers.append(product)
    return answers
