MOD = 10**9 + 7


def number_of_combinations(num: str) -> int:
    # Wrong on purpose: neighbouring numbers are compared as text, so "9" looks bigger than "10".
    n = len(num)
    ways = {}  # (start, end) -> splits of num[:end] whose last number is num[start:end]
    for end in range(1, n + 1):
        for start in range(end):
            if num[start] == '0':
                continue
            if start == 0:
                ways[(0, end)] = 1
                continue
            last = num[start:end]
            total = 0
            for prev_start in range(start):
                before = num[prev_start:start]
                in_order = before <= last
                if (prev_start, start) in ways and in_order:
                    total += ways[(prev_start, start)]
            ways[(start, end)] = total % MOD
    return sum(v for (s, e), v in ways.items() if e == n) % MOD
