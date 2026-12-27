def find_tickers(companies: list[str], tickers: list[str], headline: str) -> list[str]:
    # Each node is a dict of the characters that can come next. '$' says which name ends at the node.
    root = {}
    # The tickers of each name, since one name can have several.
    ends = {}
    for name, ticker in zip(companies, tickers):
        node = root
        for ch in name:
            node = node.setdefault(ch, {})
        node['$'] = name
        ends.setdefault(name, set()).add(ticker)
    found = set()
    collected = set()
    for i in range(len(headline)):
        node = root
        for j in range(i, len(headline)):
            child = node.get(headline[j])
            if child is None:
                break
            node = child
            if '$' in node and node['$'] not in collected:
                # Each name contributes its tickers once, however many headline positions reach its end.
                collected.add(node['$'])
                found |= ends[node['$']]
    return sorted(found)
