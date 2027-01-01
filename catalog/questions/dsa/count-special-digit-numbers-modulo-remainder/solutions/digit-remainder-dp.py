def count_special_digit_numbers(d: int, e: int, f: int) -> int:
    MOD = 10**9 + 7
    # Sieve the primes up to position d.
    is_prime = [True] * (d + 2)
    is_prime[0] = False
    is_prime[1] = False
    for i in range(2, int((d + 1) ** 0.5) + 1):
        if is_prime[i]:
            for j in range(i * i, d + 2, i):
                is_prime[j] = False
    # ways[r] counts the prefixes so far whose value leaves remainder r mod e.
    ways = [0] * e
    ways[0] = 1
    for k in range(1, d + 1):
        if is_prime[k]:
            allowed = [2, 3, 5, 7]
        elif k == 1:
            allowed = [1, 4, 6, 8, 9]
        else:
            allowed = [0, 1, 4, 6, 8, 9]
        before = ways
        ways = [0] * e
        # Only a remainder some prefix leaves has anything to extend.
        reached = [r for r in range(e) if before[r] > 0]
        for r in reached:
            # The new remainder each digit leads to.
            landed = [(r * 10 + c) % e for c in allowed]
            for nr in landed:
                ways[nr] = (ways[nr] + before[r]) % MOD
    return ways[f] % MOD
