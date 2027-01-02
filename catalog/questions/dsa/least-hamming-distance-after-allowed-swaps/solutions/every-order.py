def least_hamming_distance(source: list[int], target: list[int], allowed_swaps: list[list[int]]) -> int:
    n = len(source)
    orders = [tuple(source)]  # every order found, in the order we try them
    seen = {tuple(source)}
    best = n
    for cur in orders:  # the list grows while we walk it
        wrong = [i for i in range(n) if cur[i] != target[i]]
        distance = len(wrong)
        best = min(best, distance)
        fresh = []  # orders this one reaches first
        for a, b in allowed_swaps:
            values = list(cur)
            values[a], values[b] = values[b], values[a]
            order = tuple(values)
            if order not in seen:
                seen.add(order)
                fresh.append(order)
        orders.extend(fresh)
    return best
