MOD1 = 67108859
MOD2 = 33554393
BASE = 131


def _prefix(text: str, mod: int) -> list[int]:
    h = [0] * (len(text) + 1)
    for i, c in enumerate(text):
        h[i + 1] = (h[i] * BASE + ord(c)) % mod
    return h


def _get(h: list[int], pw: list[int], mod: int, l: int, r: int) -> int:
    return (h[r] - h[l] * pw[r - l]) % mod


def count_matches(s: str, u: str) -> int:
    n, m = len(s), len(u)
    pw1 = [1] * (n + 1)
    pw2 = [1] * (n + 1)
    for i in range(n):
        pw1[i + 1] = pw1[i] * BASE % MOD1
        pw2[i + 1] = pw2[i] * BASE % MOD2
    hs1, hs2 = _prefix(s, MOD1), _prefix(s, MOD2)
    hu1, hu2 = _prefix(u, MOD1), _prefix(u, MOD2)

    # Fingerprint of u itself, then of each u with one neighbouring pair swapped.
    targets = {_get(hu1, pw1, MOD1, 0, m) * MOD2 + _get(hu2, pw2, MOD2, 0, m)}
    for k in range(m - 1):
        a, b = ord(u[k + 1]), ord(u[k])
        t1 = (_get(hu1, pw1, MOD1, 0, k) * pw1[m - k] + (a * BASE + b) * pw1[m - k - 2]
              + _get(hu1, pw1, MOD1, k + 2, m)) % MOD1
        t2 = (_get(hu2, pw2, MOD2, 0, k) * pw2[m - k] + (a * BASE + b) * pw2[m - k - 2]
              + _get(hu2, pw2, MOD2, k + 2, m)) % MOD2
        targets.add(t1 * MOD2 + t2)

    count = 0
    for i in range(n - m + 1):
        if _get(hs1, pw1, MOD1, i, i + m) * MOD2 + _get(hs2, pw2, MOD2, i, i + m) in targets:
            count += 1
    return count
