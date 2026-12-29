MOD = 10**9 + 7


def min_operations_to_sort(s: str) -> int:
    # Wrong on purpose: counts every arrangement as distinct, so repeated letters are never divided out.
    n = len(s)
    fact = [1] * (n + 1)
    for k in range(1, n + 1):
        fact[k] = fact[k - 1] * k % MOD
    count = [0] * 26
    for ch in s:
        count[ord(ch) - ord("a")] += 1
    answer = 0
    for i, ch in enumerate(s):
        letter = ord(ch) - ord("a")
        smaller = sum(count[:letter])
        orders = fact[n - i - 1]
        added = smaller * orders % MOD
        answer = (answer + added) % MOD
        count[letter] -= 1
    return answer
