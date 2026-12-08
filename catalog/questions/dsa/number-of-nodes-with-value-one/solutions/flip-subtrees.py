def count_ones(n: int, queries: list[int]) -> int:
    value = [0] * (n + 1)
    for q in queries:
        stack = [q]
        while stack:
            v = stack.pop()
            value[v] ^= 1
            for c in (2 * v, 2 * v + 1):
                if c <= n:
                    stack.append(c)
    return sum(value)
