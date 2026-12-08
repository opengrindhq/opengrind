## Normalise each address, then count distinct results

Two addresses reach the same mailbox exactly when their rewritten forms are equal. So rewrite each address into the form that says where its mail lands, put those forms in a set, and return the size of the set.

The rewrite keeps the domain exactly as it is. For the local name, cut it at the first plus sign, so everything after that plus is gone, and then drop every dot in what is left.

Take the first example, `ann.lee+work@mailer.zone`. The local name is `ann.lee+work`. Cutting at the first plus leaves `ann.lee`. Dropping the dots leaves `annlee`. The rewritten address is `annlee@mailer.zone`. The second and third addresses also rewrite to `annlee@mailer.zone`. The fourth, `ann.l.e@mailer.zone`, rewrites to `annle@mailer.zone`. The set holds two forms, so the answer is 2.

Each address is read once, so the time is O(n × L), where n is the number of addresses and L is the longest address. The set holds one rewritten form per mailbox, so the space is also O(n × L). With at most 100 addresses of at most 100 characters, that is at most 10,000 characters of work.
