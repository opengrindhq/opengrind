A community board wants each post labelled with its topics. A topic is found by its keywords, and a keyword counts only as a whole word.

<figure data-figure="wanted"></figure>

The hard part is telling where a word starts and ends. A space may come next to it, or a comma, or nothing at all.

## Pad the text and match whole words

We start with a loose search and change it one piece at a time, on the same four posts. Once the search is right, we turn the matches into lists.

### Search for the letters

The simplest test asks whether the keyword's letters are anywhere in the post. In SQLite, `instr` does that. The picture lists each post with every keyword whose letters it has, capitals aside.

<figure data-figure="anywhere"></figure>

Capitals are solved. What's left is `bullet`: we have to say that a word ends where `bull` ends.

### Ask for a space on each side

A word in the middle of a sentence has a space before it and a space after it. So we look for the keyword together with those two spaces. In SQLite, `||` joins texts, so `' ' || word || ' '` is the keyword with a space on each side.

<figure data-figure="spaces"></figure>

`bullet` is out for good. The search now misses words that touch a comma, an exclamation mark or an apostrophe, and the question says those end a word too.

### Turn every separator into a space

We could write a separate test for each separator. It is easier to change the text, so that every word in it has a space on each side.

<figure data-figure="cleaned"></figure>

One test now fits every place where a word can stand. A comma and the space after it leave two spaces together, and that does no harm. The test needs only one space on each side.

### Keep each topic once, in number order

The test goes in the `ON` clause of a join between the posts and the keywords.

<figure data-figure="topics"></figure>

Without `DISTINCT`, the first post would list topic 2 twice.

### Give every post a row

One post is still missing from the lists. A subquery in `SELECT` runs once for each row of `bulletin_posts`, so no post is lost.

<figure data-figure="every-post"></figure>

A `LEFT JOIN` from the posts to the matches, grouped by post, would keep every post too.

Here is the whole query. `clean` holds the cleaned posts, and `hits` holds each post and topic once. In SQLite, `char(34)` is the double quote and `char(39)` is the apostrophe.

```sql
WITH clean AS (
  SELECT post_id,
         ' ' || replace(replace(replace(replace(replace(replace(
                replace(replace(replace(replace(replace(lower(body),
                '.', ' '), ',', ' '), '!', ' '), '?', ' '), ';', ' '), ':', ' '),
                '(', ' '), ')', ' '), char(34), ' '), char(39), ' '), '-', ' ')
             || ' ' AS text
  FROM bulletin_posts
),
hits AS (
  SELECT DISTINCT c.post_id, w.topic_id
  FROM clean c
  JOIN topic_words w ON instr(c.text, ' ' || lower(w.word) || ' ') > 0
)
SELECT p.post_id,
       COALESCE((SELECT group_concat(h.topic_id, ',' ORDER BY h.topic_id)
                 FROM hits h
                 WHERE h.post_id = p.post_id), 'Ambiguous!') AS topic_list
FROM bulletin_posts p
ORDER BY p.post_id;
```

### In the interview

Say first what ends a word: the start or end of the text, a space, or one of the listed separators. Then say that you will turn all of them into a space, so that one test is enough.

Test it on short posts:

- a keyword as the first word, the last word and the only word;
- a keyword next to a comma, a bracket and an apostrophe;
- a keyword inside a longer word, and one in capitals;
- two keywords of one topic, and one keyword of two topics;
- topics 2 and 10 in the same post;
- a post with no keyword, an empty post, and no posts at all.

No column is `NULL` in these tables. The only `NULL` is the one the query makes, for a post with no topic. In SQLite, `lower` changes only the letters A to Z, so ask whether posts can hold accented capitals.

The join compares every post with every keyword and searches the whole text each time. An ordinary index can't help, because the word may be anywhere in the text.

At mid level, get the word edges, the repeats and the missing post right. At senior level, also say how to make it fast. Split each post into words once, when it is saved, and store one row for each post and word. The join then compares equal words, and an index on the word finds them. Say too that joining ids into a text is written differently in other databases, for example `string_agg` in PostgreSQL.

### Check yourself

1. Why does the letter search find `bull` in `bullet`?
2. Which keywords does the search miss when it asks for a space on each side of the stored text?
3. After the separators become spaces, why do we still add a space at each end?
4. Why does the first post have more than one row for topic 2 before `DISTINCT`?
5. Why would 10 come before 2 if the ids were sorted as text?
6. What would happen to `bullet list` if the lists were made from the matches alone?
