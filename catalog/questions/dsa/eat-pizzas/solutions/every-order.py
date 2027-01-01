def max_weight(pizzas: list[int]) -> int:
    ranked = sorted(pizzas, reverse=True)
    days = len(ranked) // 4
    odd_days = (days + 1) // 2
    even_days = days // 2
    # best[odd][even]: the largest gain from that many odd and even days, in any order.
    best = [[0] * (even_days + 1) for _ in range(odd_days + 1)]
    for odd in range(odd_days + 1):
        for even in range(even_days + 1):
            used = odd + 2 * even  # an odd day uses one heavy pizza, an even day two
            if used == 0:
                continue
            gain = ranked[used - 1]  # the last day gains the last heavy pizza used
            if odd == 0:
                before = best[odd][even - 1]
            elif even == 0:
                before = best[odd - 1][even]
            else:
                odd_last = best[odd - 1][even]
                even_last = best[odd][even - 1]
                before = max(odd_last, even_last)
            total = before + gain
            best[odd][even] = total
    return best[odd_days][even_days]
