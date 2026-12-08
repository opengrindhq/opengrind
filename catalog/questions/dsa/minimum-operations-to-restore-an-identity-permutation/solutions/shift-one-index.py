def operations_to_identity(n):
    # Index 1 has the longest cycle, so when it is back home, every index is home too.
    m = n - 1
    steps = 1
    index = 2 % m
    while index != 1 % m:
        index = index * 2 % m
        steps += 1
    return steps
