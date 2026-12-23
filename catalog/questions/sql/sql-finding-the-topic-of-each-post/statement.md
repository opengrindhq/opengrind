A community board wants to label each post with its topics.

Each row of `bulletin_posts` is one post: `post_id` is different on every row, and `body` is the text. Each row of `topic_words` gives one keyword of one topic. A topic can have several keywords, and a keyword can belong to several topics. No column is ever `NULL`.

A post matches a topic when at least one of the topic's keywords is in the post as a **whole word**. Capitals don't matter: `HIKE` matches `hike`.

A whole word has one of these on each side:

- the start or the end of the text;
- a space;
- a separator: `.` `,` `!` `?` `;` `:` `(` `)` `"` `'` `-`

Any other character, such as a letter or a digit, is part of the word. So `tents` and `tent2` don't match `tent`, but `tent's` does. A keyword is a single word, with no space or separator in it.

For each post, return the ids of the topics it matches as one text:

- each id once, even when several of the topic's keywords are in the post;
- in number order, so 2 comes before 10;
- joined by commas with no spaces, as in `2,10`.

A post that matches no topic gets the text `Ambiguous!` instead.

## Output

Two columns, `post_id` and `topic_list`, with one row for each post. Sort by `post_id`, smallest first.
