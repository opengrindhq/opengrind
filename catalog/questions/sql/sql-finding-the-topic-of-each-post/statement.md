A community board keeps posts. Each row of `bulletin_posts` is one post. `post_id` is unique and `body` is the free text of the post, which is never NULL. Each row of `topic_words` says that the keyword `word` belongs to the topic `topic_id`. Neither column is ever NULL.

A keyword is a single word with no spaces, stored in any letter case. A topic can have several keywords, and the same keyword can appear under more than one topic.

A post matches a topic when one of that topic's keywords appears in the post as a whole word. Matching ignores letter case, so HIKE matches hike. A whole word is bounded on each side by the start of the text, the end of the text, a space, or one of these separators: a full stop, a comma, an exclamation mark, a question mark, a semicolon, a colon, a round bracket, a double quote mark, an apostrophe, or a hyphen. Any other character, such as a letter or a digit, is part of a word. So tents does not match tent, and fish2 does not match fish. A keyword inside a longer word does not count. For example, bull's counts as the word bull, because the apostrophe is a separator.

For each post, list the topic ids it matches. List each topic id once, even when several keywords of that topic appear in the post, or the same keyword appears twice. Join the ids with a comma and no spaces, in ascending numeric order, so topic 10 comes after topic 2. A post that matches no topic still appears, with the text 'Ambiguous!' in place of the list. No post is dropped. If the posts table is empty, nothing is returned.

## Output

Two columns: `post_id` and `topic_list`. One row for each post, in ascending order of `post_id`. Each post appears once.
