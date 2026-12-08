MOD = 10**9 + 7


def length_after_transformations(s, t, nums):
    # step[c][d]: how many letters d one letter c turns into in a single transformation.
    step = [[0] * 26 for _ in range(26)]
    for c in range(26):
        for k in range(1, nums[c] + 1):
            step[c][(c + k) % 26] += 1
    # counts[d]: how many letters d the string has now. Apply step t times by squaring it.
    counts = [0] * 26
    for ch in s:
        counts[ord(ch) - 97] += 1
    power = step
    while t:
        if t & 1:
            counts = [sum(counts[c] * power[c][d] for c in range(26)) % MOD for d in range(26)]
        power = matmul(power, power)
        t >>= 1
    return sum(counts) % MOD


def matmul(a, b):
    cols = list(zip(*b))
    return [[sum(x * y for x, y in zip(row, col)) % MOD for col in cols] for row in a]
