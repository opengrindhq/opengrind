def find_tickers(companies: list[str], tickers: list[str], headline: str) -> list[str]:
    found = set()
    for name, ticker in zip(companies, tickers):
        for i in range(len(headline) - len(name) + 1):
            matched = 0
            for ch in name:
                seen = headline[i + matched]
                if seen != ch:
                    break
                matched += 1
            if matched == len(name):
                found.add(ticker)
                break
    return sorted(found)
