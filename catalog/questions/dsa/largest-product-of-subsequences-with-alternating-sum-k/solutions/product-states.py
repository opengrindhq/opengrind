def max_product(nums: list[int], k: int, limit: int) -> int:
    OFF = sum(nums)  # every alternating sum lies between -OFF and OFF, so bit OFF + sum holds it
    OVER = limit + 1  # stands for any product above the limit
    # Multiplying by 0 gives 0 even from an over-limit product, so OVER is kept rather than dropped.

    def times(p: int, v: int) -> int:
        if v == 0 or p == 0:
            return 0
        if p == OVER or p * v > limit:
            return OVER
        return p * v

    # cur[(parity, product)] is a bitset of the alternating sums of non-empty subsequences in that state.
    # parity is the length of the subsequence mod 2: the next number gets a plus sign when it is even.
    cur: dict[tuple[int, int], int] = {}
    for v in nums:
        start = times(1, v)
        ext = {(1, start): 1 << (OFF + v)}  # v on its own
        for (par, p), bits in cur.items():
            grown = times(p, v)
            moved = bits << v if par == 0 else bits >> v  # every sum in the set changes by v at once
            ext[(1 - par, grown)] = ext.get((1 - par, grown), 0) | moved
        for key, bits in ext.items():
            cur[key] = cur.get(key, 0) | bits

    target = OFF + k
    best = -1
    if 0 <= target <= 2 * OFF:
        for (_, product), bits in cur.items():
            if product != OVER and (bits >> target) & 1:
                found = product
                best = max(best, found)
    return best
