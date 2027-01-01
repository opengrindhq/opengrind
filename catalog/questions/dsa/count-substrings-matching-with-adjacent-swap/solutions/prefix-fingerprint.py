MOD1 = 67108859
MOD2 = 33554393
BASE = 131


def prefix_numbers(text: str, mod: int) -> list[int]:
    h = [0] * (len(text) + 1)
    for i, c in enumerate(text):
        h[i + 1] = (h[i] * BASE + ord(c)) % mod
    return h


def cut(h: list[int], pw: list[int], mod: int, l: int, r: int) -> int:
    # The number of the letters from l up to, not including, r.
    return (h[r] - h[l] * pw[r - l]) % mod


def count_matches(s: str, u: str) -> int:
    n, m = len(s), len(u)
    pw1 = [1] * (n + 1)
    pw2 = [1] * (n + 1)
    for j in range(n):
        pw1[j + 1] = pw1[j] * BASE % MOD1
        pw2[j + 1] = pw2[j] * BASE % MOD2
    hs1, hs2 = prefix_numbers(s, MOD1), prefix_numbers(s, MOD2)
    hu1, hu2 = prefix_numbers(u, MOD1), prefix_numbers(u, MOD2)

    # The two numbers of u itself, then of u with positions k and k + 1 swapped.
    first, second = [hu1[m]], [hu2[m]]
    targets = {first[0] * MOD2 + second[0]}
    for k in range(m - 1):
        swapped = ord(u[k + 1]) * BASE + ord(u[k])
        before = cut(hu1, pw1, MOD1, 0, k) * pw1[m - k]
        pair = swapped * pw1[m - k - 2]
        after = cut(hu1, pw1, MOD1, k + 2, m)
        first.append((before + pair + after) % MOD1)

        before2 = cut(hu2, pw2, MOD2, 0, k) * pw2[m - k]
        pair2 = swapped * pw2[m - k - 2]
        after2 = cut(hu2, pw2, MOD2, k + 2, m)
        second.append((before2 + pair2 + after2) % MOD2)
        targets.add(first[k + 1] * MOD2 + second[k + 1])

    count = 0
    for i in range(n - m + 1):
        window1 = cut(hs1, pw1, MOD1, i, i + m)
        window2 = cut(hs2, pw2, MOD2, i, i + m)
        if window1 * MOD2 + window2 in targets:
            count += 1
    return count
