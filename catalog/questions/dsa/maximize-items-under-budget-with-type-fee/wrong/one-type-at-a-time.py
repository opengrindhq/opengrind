def max_items_under_budget(costs, types, budget, fee):
    # Wrong on purpose: never mixes the types, so once the fee is paid only type-1 items are taken.
    def count_within(ordered, limit):
        total = 0
        count = 0
        for cost in ordered:
            if total + cost > limit:
                break
            total += cost
            count += 1
        return count

    zeros = sorted(c for c, t in zip(costs, types) if t == 0)
    ones = sorted(c for c, t in zip(costs, types) if t == 1)
    return max(count_within(zeros, budget), count_within(ones, budget - fee))
