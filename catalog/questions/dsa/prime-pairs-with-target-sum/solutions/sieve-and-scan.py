def find_prime_pairs(n: int) -> list[list[int]]:
    # is_prime[k] stays True until a smaller prime that divides k strikes it out.
    is_prime = [True] * (n + 1)
    is_prime[0] = is_prime[1] = False
    root = int(n ** 0.5)
    for p in range(2, root + 1):
        if is_prime[p]:
            # A multiple between p and p * p has a smaller prime factor, so it is already gone.
            square = p * p
            is_prime[square::p] = [False] * len(range(square, n + 1, p))

    # Past half of n, the same pairs come back with x and y swapped.
    pairs = []
    for x in range(2, n // 2 + 1):
        y = n - x
        if is_prime[x] and is_prime[y]:
            pairs.append([x, y])
    return pairs
