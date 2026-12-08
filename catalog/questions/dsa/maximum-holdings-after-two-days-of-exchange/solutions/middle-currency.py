def max_amount(initial_currency, pairs1, rates1, pairs2, rates2):
    def amounts_from_start(pairs, rates):
        # Units of each currency that one unit of the start buys on this day.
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
    best = 1.0
    for currency, amount in day1.items():
        if currency in day2:
            # Going out on day one and back on day two through the same currency.
            best = max(best, amount / day2[currency])
    return best
