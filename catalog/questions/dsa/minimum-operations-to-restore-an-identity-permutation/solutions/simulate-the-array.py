def operations_to_identity(n):
    perm = list(range(n))
    steps = 0
    while True:
        perm = [perm[i // 2] if i % 2 == 0 else perm[n // 2 + (i - 1) // 2] for i in range(n)]
        steps += 1
        if perm == list(range(n)):
            return steps
