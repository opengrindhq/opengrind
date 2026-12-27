You are given a list of companies and a headline. Company `companies[i]` has the ticker `tickers[i]`. Two companies may share a ticker, and a name may be listed more than once with different tickers.

Return the ticker of every company whose name appears in the headline as a run of consecutive characters.

- Case matters: `Apex` does not match `apex`.
- Spaces count like any other character.
- A name counts even inside a longer word or a longer name.

Return each ticker once, in alphabetical order. If no name appears, return an empty list.

<figure data-figure="question"></figure>

## Constraints

- `1 <= companies.length == tickers.length <= 10^4`
- Each company name has 1 to 20 characters, all letters or spaces.
- Each ticker has 1 to 5 uppercase letters.
- `headline` has 1 to 10^5 characters, all letters or spaces.
