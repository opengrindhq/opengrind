MOD = 10**9 + 7


def min_operations_to_sort(s: str) -> int:
    n = len(s)
    fact = [1] * (n + 1)
    for i in range(1, n + 1):
        fact[i] = fact[i - 1] * i % MOD
    inv_fact = [1] * (n + 1)
    inv_fact[n] = pow(fact[n], MOD - 2, MOD)
    for i in range(n, 0, -1):
        inv_fact[i - 1] = inv_fact[i] * i % MOD

    count = [0] * 26
    for ch in s:
        count[ord(ch) - ord("a")] += 1

    answer = 0
    for i, ch in enumerate(s):
        letter = ord(ch) - ord("a")
        smaller = sum(count[:letter])
        if smaller:
            # Arrangements of the letters still to place that start with a smaller letter, summed over those letters.
            weight = 1
            for c in count:
                weight = weight * inv_fact[c] % MOD
            answer = (answer + fact[n - i - 1] * weight % MOD * smaller) % MOD
        count[letter] -= 1
    return answer
