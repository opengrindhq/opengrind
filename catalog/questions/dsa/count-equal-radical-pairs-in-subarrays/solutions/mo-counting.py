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

    rads = [radical(x) for x in a]
    ids: dict[int, int] = {}
    key = [ids.setdefault(rad, len(ids)) for rad in rads]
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
            i = cr
            k = key[i]
            same = cnt[k]
            cur += same
            cnt[k] = same + 1
        while cl > l:
            cl -= 1
            i = cl
            k = key[i]
            same = cnt[k]
            cur += same
            cnt[k] = same + 1
        while cr > r:
            i = cr
            k = key[i]
            same = cnt[k] - 1
            cur -= same
            cnt[k] = same
            cr -= 1
        while cl < l:
            i = cl
            k = key[i]
            same = cnt[k] - 1
            cur -= same
            cnt[k] = same
            cl += 1
        ans[idx] = cur
    return ans
