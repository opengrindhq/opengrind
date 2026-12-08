def count_pairs(a: list[int], left: list[int], right: list[int]) -> list[int]:
    def radical(x: int) -> int:
        r, p = 1, 2
        while p * p <= x:
            if x % p == 0:
                r *= p
                while x % p == 0:
                    x //= p
            p += 1
        return r * x if x > 1 else r

    ids: dict[int, int] = {}
    key = [ids.setdefault(radical(x), len(ids)) for x in a]
    n, q = len(a), len(left)
    block = max(1, int(n ** 0.5))
    order = sorted(range(q), key=lambda i: (left[i] // block, right[i] if (left[i] // block) % 2 == 0 else -right[i]))
    cnt = [0] * len(ids)
    ans = [0] * q
    cur = 0
    cl, cr = 0, -1
    for idx in order:
        l, r = left[idx], right[idx]
        while cr < r:
            cr += 1
            cur += cnt[key[cr]]
            cnt[key[cr]] += 1
        while cl > l:
            cl -= 1
            cur += cnt[key[cl]]
            cnt[key[cl]] += 1
        while cr > r:
            cnt[key[cr]] -= 1
            cur -= cnt[key[cr]]
            cr -= 1
        while cl < l:
            cnt[key[cl]] -= 1
            cur -= cnt[key[cl]]
            cl += 1
        ans[idx] = cur
    return ans
