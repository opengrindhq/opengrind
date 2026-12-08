def max_amount(initial_currency, pairs1, rates1, pairs2, rates2):
    # Wrong on purpose: the best day one amount and the best day two return are picked separately,
    # even when they go through different currencies.
    def amounts_from_start(pairs, rates):
        graph = {}
        for (a, b), r in zip(pairs, rates):
            graph.setdefault(a, []).append((b, r))
            graph.setdefault(b, []).append((a, 1 / r))
        value = {initial_currency: 1.0}
        stack = [initial_currency]
        while stack:
            cur = stack.pop()
            for nxt, r in graph.get(cur, []):
                if nxt not in value:
                    value[nxt] = value[cur] * r
                    stack.append(nxt)
        return value

    day1 = amounts_from_start(pairs1, rates1)
    day2 = amounts_from_start(pairs2, rates2)
    best_day_one = max(day1.values())
    best_day_two_return = max(1 / v for v in day2.values())
    return best_day_one * best_day_two_return
