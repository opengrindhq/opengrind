You send one message to each address in the array `emails`. Different addresses can reach the same mailbox. Return how many different mailboxes receive mail.

An address is a **local name**, then one `@`, then a **domain name**: in `ann.lee@mailer.zone`, the local name is `ann.lee` and the domain name is `mailer.zone`.

Two rules decide which mailbox an address reaches. Both apply to the local name only, and one address can need both.

- Dots are ignored. `a.b@mailer.zone` reaches the same mailbox as `ab@mailer.zone`.
- The first `+` and everything after it are ignored. `ab+news@mailer.zone` reaches the same mailbox as `ab@mailer.zone`.

The domain name never changes, so its dots count. An address may appear more than once in `emails`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= emails.length <= 100`
- `1 <= emails[i].length <= 100`
- `emails[i]` consists of lowercase letters, digits, `+`, `.` and `@`.
- Each `emails[i]` contains exactly one `@`.
- The local name and the domain name are never empty.
- The local name never starts with `+`, and the domain name never contains `+`.
