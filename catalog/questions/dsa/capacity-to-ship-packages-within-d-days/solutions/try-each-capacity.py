def ship_within_days(weights: list[int], days: int) -> int:
    # The heaviest package ships whole, so no smaller capacity can work. The total always does.
    for capacity in range(max(weights), sum(weights) + 1):
        # Load greedily: a package starts a new day only when it would push the open day over the capacity.
        loads, load = [[]], 0
        for w in weights:
            grown = load + w
            if grown > capacity:
                loads.append([w])
                load = w
            else:
                loads[-1].append(w)
                load = grown
        needed = len(loads)
        if needed <= days:
            return capacity
