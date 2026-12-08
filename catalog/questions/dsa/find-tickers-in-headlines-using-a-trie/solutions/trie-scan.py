def find_tickers(companies: list[str], tickers: list[str], headline: str) -> list[str]:
    root = {}
    for name, ticker in zip(companies, tickers):
        node = root
        for ch in name:
            node = node.setdefault(ch, {})
        node.setdefault('$', set()).add(ticker)
    found = set()
    collected = set()
    for i in range(len(headline)):
        node = root
        for j in range(i, len(headline)):
            node = node.get(headline[j])
            if node is None:
                break
            if '$' in node and id(node) not in collected:
                # Each name end contributes its tickers once, however many headline positions reach it.
                collected.add(id(node))
                found |= node['$']
    return sorted(found)
