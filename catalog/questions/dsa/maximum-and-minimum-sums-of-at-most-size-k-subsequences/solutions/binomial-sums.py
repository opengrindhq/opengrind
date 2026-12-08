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
        for m in range(1, n + 1):
            # One more free element: the sum over t <= r of C(m, t) is twice the old sum, minus C(m - 1, r).
            ways[m] = (2 * ways[m - 1] - choose(m - 1)) % MOD

    # prefix[x]: ways summed over m = 0..x.
    prefix = [0] * (n + 1)
    running = 0
    for m in range(n):
        running = (running + ways[m]) % MOD
        prefix[m] = running

    def before(x: int) -> int:
        return prefix[x] if x >= 0 else 0

    total = 0
    for i in range(n):
        # a[i] is the smallest end of pairs with a later element, and the largest end of pairs with an earlier one.
        total += 2 * a[i] + a[i] * before(n - 2 - i) + a[i] * before(i - 1)
    return total % MOD
