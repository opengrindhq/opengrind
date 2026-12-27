function findTickers(companies, tickers, headline) {
    const found = new Set();
    companies.forEach((name, k) => {
        for (let i = 0; i + name.length <= headline.length; i++) {
            let matched = 0;
            for (const ch of name) {
                const seen = headline[i + matched];
                if (seen !== ch) break;
                matched++;
            }
            if (matched === name.length) {
                found.add(tickers[k]);
                break;
            }
        }
    });
    return [...found].sort();
}
