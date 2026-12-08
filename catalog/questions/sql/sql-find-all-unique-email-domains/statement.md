A choir keeps one row for each member in `choir_members`. Each row is one member. `contact_email` is the member's email address, or NULL when no address is on file. Every stored address has exactly one @ sign and no spaces. The domain of an address is the text after its @ sign.

Domains do not depend on capitals. A domain typed in capitals and the same domain typed in lower case are one domain. Write every domain in lower case. A domain can have more than two parts. A subdomain, with an extra part in front of its parent's name, is a different domain from the parent, so never merge the two.

Return each domain that ends in `.com`, with the number of addresses that use it. Leave out members with a NULL address, and leave out every domain that does not end in `.com`, such as any domain ending in `.org`, or a domain that only has the letters com in the middle. If no domain qualifies, return no rows.

## Output

Two columns: `domain`, the lower-case domain, and `address_count`, the number of addresses that use it. One row for each domain, in ascending order of `domain`. Each domain appears once.
