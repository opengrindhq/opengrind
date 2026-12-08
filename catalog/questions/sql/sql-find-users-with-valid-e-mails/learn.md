## Pattern

Checking text values against a fixed shape, where each part of the text has its own rule.

## Key insight

Split the address at its @ sign, then test each piece on its own. The part before the @ may use only certain characters and must start with a letter. The part after the @ must match one fixed value exactly. A loose test on the whole text lets bad pieces through.

## Questions that lead there

1. In the example, which accounts should come back, and which one do you keep out first?
2. Account 2 starts with a digit. Which rule does it break, and which of your tests catches it?
3. Account 3 has a different domain. Which of your tests rejects it, and what exactly does that test compare?
4. Take account 4, with its capital letters and dash. Should a capital letter in the name make it invalid?
5. Which characters does the rule allow before the @? Is a plus sign allowed, and how would you ask whether every character is in the allowed set?
6. What should the query do with account 5, whose address is NULL?
7. If an address had the domain mailhub.test followed by .uk, would its domain still be exact? What about an address with a second @ sign?

## Traps

- **Testing the whole address with a loose pattern.** Ask: Does a test on the whole address check the allowed characters before the @? Run `forbidden-chars`.
- **Checking the domain as a fragment.** Ask: Where in the address must mailhub.test sit, and what may come after it? Run `domain-suffix`.
- **Forgetting the first-letter rule.** Ask: What does account 2 look like to your check? Run `digit-first`.
- **Letting a text match ignore case.** Ask: Does your domain test accept MAILHUB.TEST? Run `mixed-case`.
- **Mishandling NULL or empty text.** Ask: What does your test return when the address is NULL, or empty text? Run `null-email`.

## Prerequisites

- Filtering rows with WHERE and a comparison.
- Cutting text at a position, and finding a character in text.
- Knowing that a test on a NULL value is neither yes nor no.
- Reading a rule written as a list of conditions that must all hold.
