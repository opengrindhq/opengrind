You are given a string `s`. It is either an email address or a phone number. Return a masked copy, which hides most of it by the rules below.

<figure data-figure="question"></figure>

## Email address

An email address is a name of at least two letters, then one `@`, then a domain. The domain is made of letters with one dot somewhere between them.

- Make every letter lowercase, in the name and in the domain.
- Keep the first and the last letter of the name. Put exactly five asterisks, `*****`, between them in place of the other letters, however many there are.
- Keep the `@` and the domain.

## Phone number

A phone number has 10 to 13 digits. The last ten are the local number. Any digits before them are the country code, so it has zero to three digits. The separators `+`, `-`, `(`, `)` and space can appear anywhere.

Drop every separator, then return one of these forms, where `XXXX` stands for the last four digits:

- `***-***-XXXX` when there is no country code
- `+*-***-***-XXXX` when the country code has one digit
- `+**-***-***-XXXX` when the country code has two digits
- `+***-***-***-XXXX` when the country code has three digits

## Constraints

- `s` is a valid email address or a valid phone number.
- For an email address, `8 <= s.length <= 40`. It holds only English letters, one `@` and one dot.
- For a phone number, `10 <= s.length <= 20`. It holds only digits and the separators above.
