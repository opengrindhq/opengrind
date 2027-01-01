MOD = 10**9 + 7


def min_max_sums(nums: list[int], k: int) -> int:
    a = sorted(nums)
    n = len(a)
    r = k - 2  # elements that may sit between a chosen pair

    # ways[m]: subsets of m free elements with at most r picked, that is the sum of C(m, t) for t <= r.
    ways = [0] * (n + 1)
    if r >= 0:
        fact = [1] * (n + 1)
        for i in range(1, n + 1):
            fact[i] = fact[i - 1] * i % MOD
        inv = [1] * (n + 1)
        inv[n] = pow(fact[n], MOD - 2, MOD)
        for i in range(n, 0, -1):
            inv[i - 1] = inv[i] * i % MOD

        def choose(m: int) -> int:
            return 0 if m < r else fact[m] * inv[r] % MOD * inv[m - r] % MOD

        ways[0] = 1
        for m in range(1, n - 1):  # two ends leave at most n - 2 elements between them
            # One more free element: each old pick leaves it out or takes it, but a pick of r is full and can't take it.
            old = ways[m - 1]
            full = choose(m - 1)
            ways[m] = (2 * old - full) % MOD

    # prefix[x]: ways summed over m = 0..x.
    prefix = [0] * (n + 1)
    running = 0
    for m in range(n - 1):
        running = (running + ways[m]) % MOD
        prefix[m] = running

    def before(x: int) -> int:
        return prefix[x] if x >= 0 else 0

    total = 0
    for i in range(n):
        value = a[i]
        as_smallest = before(n - 2 - i)  # the largest is one of the n - 1 - i elements after it
        as_largest = before(i - 1)  # the smallest is one of the i elements before it
        # Alone, it is both the smallest and the largest, so it counts twice.
        added = value * (2 + as_smallest + as_largest)
        total = (total + added) % MOD
    return total
