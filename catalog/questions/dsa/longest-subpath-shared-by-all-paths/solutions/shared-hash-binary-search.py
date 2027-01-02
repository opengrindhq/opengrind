def longest_common_subpath(n: int, paths: list[list[int]]) -> int:
    # Two primes below 2^26: a combined key stays under 2^53, so every language can hold it exactly.
    M1, M2 = 67108859, 33554393
    B1, B2 = 131, 137
    shortest = min(len(p) for p in paths)
    pow1, pow2 = [1] * (shortest + 1), [1] * (shortest + 1)
    for i in range(1, shortest + 1):
        pow1[i] = pow1[i - 1] * B1 % M1
        pow2[i] = pow2[i - 1] * B2 % M2
    prefixes = []
    for path in paths:
        h1, h2 = [0] * (len(path) + 1), [0] * (len(path) + 1)
        for i, city in enumerate(path):
            h1[i + 1] = (h1[i] * B1 + city + 1) % M1
            h2[i + 1] = (h2[i] * B2 + city + 1) % M2
        prefixes.append((h1, h2))

    def run_keys(k: int, length: int) -> set[int]:
        h1, h2 = prefixes[k]
        keys = set()
        for s in range(len(paths[k]) - length + 1):
            end = s + length
            a = (h1[end] - h1[s] * pow1[length]) % M1
            b = (h2[end] - h2[s] * pow2[length]) % M2
            key = a * M2 + b
            keys.add(key)
        return keys

    def shared(length: int) -> bool:
        common = run_keys(0, length)
        for k in range(1, len(paths)):
            common &= run_keys(k, length)
            if not common:
                return False
        return bool(common)

    lo, hi = 0, shortest
    while lo < hi:
        mid = (lo + hi + 1) // 2
        if shared(mid):
            lo = mid
        else:
            hi = mid - 1
    return lo
