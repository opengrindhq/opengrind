def profitable_schemes(n: int, min_profit: int, group: list[int], profit: list[int]) -> int:
    MOD = 10 ** 9 + 7
    k = len(group)
    count = 0
    # Bit i of mask says whether crime i is in the set.
    for mask in range(1 << k):
        chosen = [i for i in range(k) if mask >> i & 1]
        members = sum(group[i] for i in chosen)
        earned = sum(profit[i] for i in chosen)
        if members <= n and earned >= min_profit:
            count += 1
    return count % MOD
