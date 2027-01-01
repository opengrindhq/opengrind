def count_k_reducible_numbers(s: str, k: int) -> int:
    MOD = 10**9 + 7
    n = int(s, 2)
    count = 0
    for number in range(1, n):
        path = [number]  # the number, then what each step turns it into
        while path[-1] > 1:
            path.append(bin(path[-1]).count("1"))
        steps = len(path) - 1
        if steps <= k:
            count += 1
    return count % MOD
