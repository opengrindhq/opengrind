You are given a string `s`. It is one piece of contact text: a mail address or a phone number. Write out a masked copy that hides most of it, following the rules below.

## Email addresses

An email address has a name made of at least two letters, then one `@`, then a domain. The domain is made of letters and has exactly one dot, somewhere in the middle.

To mask an email address:

- Make every letter lowercase, in the name and in the domain.
- Keep the first and the last letter of the name. Put exactly five asterisks, `*****`, in place of everything between them.
- Keep the `@` and the domain as they are, apart from the lowercasing.

## Phone numbers

A phone number has 10 to 13 digits. The final ten digits are the local number. Any digits before them form the country code, which has zero to three digits. Separators such as `+`, `-`, `(`, `)` and spaces can appear anywhere between the digits.

To mask a phone number, drop every separator, then print the result in one of these forms, where `XXXX` stands for the last four digits of the local number:

- `***-***-XXXX` when there is no country code.
- `+*-***-***-XXXX` when the country code has one digit.
- `+**-***-***-XXXX` when the country code has two digits.
- `+***-***-***-XXXX` when the country code has three digits.

## Constraints

- `s` is a valid email address or a valid phone number.
- For an email address, `8 <= s.length <= 40`. It has exactly one `@` and exactly one dot.
- For a phone number, `10 <= s.length <= 20`. It contains only digits, spaces, `(`, `)`, `-` and `+`.
