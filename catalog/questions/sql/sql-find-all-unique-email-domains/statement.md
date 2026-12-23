A choir keeps one row in `choir_members` for each member. `contact_email` is the member's email address, or NULL if the choir has none. Every address has exactly one `@` and no spaces.

The domain of an address is the text after the `@`. Find every domain that ends in `.com`, and count the members whose address is at that domain.

- Capitals make no difference. A domain typed with capitals is the same domain as the one in lower case, and the result shows it in lower case.
- A subdomain is another domain with a part added in front, such as `mail.`. It is a different domain, with its own count.
- `.com` must be the end of the domain. A domain with `com` only earlier in it, such as one that ends in `.com.au`, is left out.

If no domain ends in `.com`, return no rows.

## Output

Two columns, in this order: `domain`, in lower case, and `address_count`, the number of members with an address at that domain. One row for each domain, ordered by `domain` from A to Z.
