You are given a list of companies and a headline. Company `companies[i]` has the ticker `tickers[i]`. Two companies may share a ticker.

Return every ticker whose company name appears in the headline as a run of consecutive characters. Matching is case-sensitive. A name counts even when it sits inside a longer word, or inside a longer name. A ticker is returned once, however many times its names appear. Return the tickers in alphabetical order.

## Constraints

- `1 <= companies.length == tickers.length <= 10^4`
- Each company name has 1 to 20 characters, all letters or spaces.
- Each ticker has 1 to 5 uppercase letters.
- `headline` has 1 to 10^5 characters, all letters or spaces.
