def product_queries(n, queries):
    # Wrong on purpose: stores products modulo 10^9 + 7, then divides one remainder by another.
    MOD = 10**9 + 7
    powers = [1 << i for i in range(n.bit_length()) if (n >> i) & 1]
    products = [1]
    for power in powers:
        products.append(products[-1] * power % MOD)
    answers = []
    for left, right in queries:
        through_right = products[right + 1]
        before_left = products[left]
        answers.append(through_right // before_left)
    return answers
