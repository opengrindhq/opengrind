MOD = 10**9 + 7


def min_operations_to_sort(s: str) -> int:
    n = len(s)
    fact = [1] * (n + 1)  # fact[k]: how many orders k different letters have
    for k in range(1, n + 1):
        fact[k] = fact[k - 1] * k % MOD
    inv_fact = [1] * (n + 1)  # multiplying by inv_fact[k] divides by fact[k] under the modulus
    inv_fact[n] = pow(fact[n], MOD - 2, MOD)
    for k in range(n, 0, -1):
        inv_fact[k - 1] = inv_fact[k] * k % MOD

    count = [0] * 26
    for ch in s:
        count[ord(ch) - ord("a")] += 1

    answer = 0
    for i, ch in enumerate(s):
        letter = ord(ch) - ord("a")
        smaller = sum(count[:letter])  # unused letters that could stand here and come earlier
        orders = fact[n - i - 1]  # orders of the letters behind this place
        told_apart = smaller * orders % MOD  # as if equal letters were different
        added = told_apart
        if smaller:
            for c in count:
                added = added * inv_fact[c] % MOD  # c equal letters in any order are one string
        answer = (answer + added) % MOD
        count[letter] -= 1
    return answer
