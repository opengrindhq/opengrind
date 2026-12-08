Each address is written as a left part, the local name, then one `@` sign, then the right part, the domain name. The local name can contain lowercase letters, dots `.` and plus signs `+`. The domain name can contain lowercase letters and dots.

Mail is delivered to the same mailbox in these cases:

- Dots in the local name are ignored. `a.b` reaches the same mailbox as `ab`.
- In the local name, the first plus sign and everything after it are ignored. `ab+news` reaches the same mailbox as `ab`.
- The domain name is never changed by these rules.

Both rules can apply to the same address.

Given an array of addresses `emails`, where one message is sent to each address, return how many different mailboxes receive mail.

## Constraints

- `1 <= emails.length <= 100`
- `1 <= emails[i].length <= 100`
- Each `emails[i]` contains exactly one `@` sign.
- The local name and the domain name are never empty.
- The local name never starts with a plus sign.
- `emails[i]` consists of lowercase letters, `+`, `.` and `@`.
