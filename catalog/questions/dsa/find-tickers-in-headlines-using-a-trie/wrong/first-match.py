def find_tickers(companies: list[str], tickers: list[str], headline: str) -> list[str]:
    # Wrong on purpose: from each position, stop at the first name that ends there.
    root = {}
    for name, ticker in zip(companies, tickers):
        node = root
        for ch in name:
            node = node.setdefault(ch, {})
        node.setdefault('$', set()).add(ticker)
    found = set()
    for i in range(len(headline)):
        node = root
        for j in range(i, len(headline)):
            node = node.get(headline[j])
            if node is None:
                break
            if '$' in node:
                found |= node['$']
                break
    return sorted(found)
