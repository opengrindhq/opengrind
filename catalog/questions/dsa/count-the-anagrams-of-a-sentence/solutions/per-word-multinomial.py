MOD = 10**9 + 7


def count_sentence_anagrams(s):
    words = s.split(" ")
    n = len(s)
    fact = [1] * (n + 1)
    for i in range(1, n + 1):
        fact[i] = fact[i - 1] * i % MOD
    inv_fact = [1] * (n + 1)
    inv_fact[n] = pow(fact[n], MOD - 2, MOD)
    for i in range(n, 0, -1):
        inv_fact[i - 1] = inv_fact[i] * i % MOD
    total = 1
    for word in words:
        ways = fact[len(word)]
        counts = {}
        for ch in word:
            counts[ch] = counts.get(ch, 0) + 1
        for ch, c in counts.items():
            ways = ways * inv_fact[c] % MOD
        total = total * ways % MOD
    return total
