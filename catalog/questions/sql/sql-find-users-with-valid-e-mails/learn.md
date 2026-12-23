## Pattern

Checking a text against several rules, when each rule is about a different part of the text.

## Key insight

Cut the address at its @ and give each rule its own small test. The part after the @ needs only an equality. To check that every character of the name is allowed, look for one that isn't, and keep the names that have none.

## Questions that lead there

1. Which of these seven accounts should come back, and what is wrong with each of the others? (picture: wanted)
2. Suppose we only ask that the address ends in @mailhub.test. Which bad accounts get in, and what does that pattern never look at? (picture: whole-text)
3. The rules are about different parts of the address. Where would you cut it, and what do the two parts hold when there is no @? (picture: split)
4. Only one domain is allowed. What is the simplest test for it, and what does that test say about MAILHUB.TEST? (picture: domain)
5. The text mailhub.test passes the domain test with no @ in it. What could you ask about the place of the @ to stop it? (picture: domain)
6. What happens to mailhub.test.uk if we only ask that the address contains @mailhub.test? (picture: domain-end)
7. A pattern asks for one allowed character and then anything. How much of sam+ads does it check? (picture: characters)
8. How else could you say "every character is allowed", so that finding one character settles it? (picture: characters)
9. Before the @, 7up, _x and -q use only allowed characters. Which rule do they break, and what must you test for it? (picture: first-letter)
10. Run every test on the text mailhub.test, whose name is empty. Which one fails? (picture: answer)
11. Account 6 has no address. What does each test give for it, and what does WHERE do with that? (picture: answer)

## Traps

- **Testing only the end of the address.** A plus sign or a space before the @ gets in. Ask: "What does your test say about the text before the @?" Let them run `forbidden-chars`.
- **Ignoring capitals in the domain.** MAILHUB.TEST gets in. Ask: "Is MAILHUB.TEST the same text as mailhub.test?" Let them run `mixed-case`.
- **Looking for the domain anywhere.** mailhub.test.uk gets in. Ask: "What may come after mailhub.test?" Let them run `domain-suffix`.
- **Forgetting the first character.** 7up gets in, because a digit is allowed later in the name. Ask: "What may the name start with?" Let them run `digit-first`.
- **Not checking that there is an @.** The plain text mailhub.test gets in. Ask: "What are the two parts when there is no @?" Let them run `rule-by-rule`.

## Prerequisites

- Filtering rows with WHERE, which keeps a row only when its test is true.
- Finding a character in a text, and taking out a piece of the text.
- Matching text against a pattern.
- NULL: a test on it gives NULL, which is neither true nor false.
