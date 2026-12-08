def product_queries(n, queries):
    # Wrong on purpose: adds the powers in each range instead of multiplying them.
    powers = [1 << i for i in range(n.bit_length()) if (n >> i) & 1]
    prefix = [0]
    for p in powers:
        prefix.append(prefix[-1] + p)
    return [(prefix[right + 1] - prefix[left]) % (10**9 + 7) for left, right in queries]
