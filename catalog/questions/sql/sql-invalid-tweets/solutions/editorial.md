A chat app wants to find the lines that are too long: more than 15 characters. Here are six lines people posted.

<figure data-figure="lines"></figure>

The query is one short filter. The hard part is saying exactly what it measures. What is one character, is 15 already too long, and what is the size of a message that isn't there?

## Count characters and keep those over the limit

### Step 1: measure one message

We can't compare a text with 15, so each message first needs a size. There are two sizes to choose from. A **character** is one letter, space, mark or emoji. A **byte** is a unit of storage, and one character can take several.

For plain English letters the two sizes are equal, so a mistake here stays hidden. Take the line with an accent and four euro signs.

<figure data-figure="one-message"></figure>

The rule is about characters, so we want the first total. In SQLite, `length(message)` on a text column gives exactly that. Emoji are the usual way to meet this in a chat app: most take four bytes each, so four of them already pass 15 bytes.

### Step 2: measure every line

`length(message)` runs once for each row and gives that row's size. The second table shows what happens if we filter on bytes instead. In SQLite that takes an extra step, `length(CAST(message AS BLOB))`, which turns the text into its raw bytes before measuring it.

<figure data-figure="every-size"></figure>

Both filters treat the plain English lines the same way. Only the line with the accent and euro signs tells them apart, so it is the one to test with.

### Step 3: compare with the limit

`WHERE` tests each row and keeps those that pass. "More than 15" is `>`, but it is easy to write `>=`. Two lines in our table show the difference.

<figure data-figure="at-or-over"></figure>

The two tests agree on every size except 15 itself. That makes a message of exactly 15 characters the one that catches this mistake.

### Step 4: leave the missing message alone

NULL means there is no value. A missing message has no length, so `length(NULL)` is NULL, and comparing NULL with 15 gives NULL again. It is tempting to add a test for this case. Step through what each version keeps, on a new table of five other lines.

<figure data-figure="missing-message"></figure>

So `WHERE length(message) > 15` already handles a missing message. An empty message drops out for a plainer reason: its size is 0.

### The whole query

`WHERE` keeps the lines over the limit, `SELECT` returns their ids, and `ORDER BY` puts the ids in order.

```sql
SELECT line_id
FROM chat_lines
WHERE length(message) > 15
ORDER BY line_id;
```

On our six lines it returns two ids.

<figure data-figure="result"></figure>

Keep the `ORDER BY` even if the rows already come out in order. Without it, the database may return them in any order.

### In the interview

Say first what you are counting: characters, not bytes. Then say that a message of exactly 15 is not too long. Both take one sentence, and they settle the whole query.

The name of the function depends on the database. In SQLite and PostgreSQL, `length` counts the characters of a text. In MySQL, `LENGTH` counts bytes and `CHAR_LENGTH` counts characters. Ask which database you are on, or say which one you assume.

Test four messages by hand: one of exactly 15 characters, a short one full of emoji, one made only of spaces, and one that is missing. Spaces count, so don't trim the message first. Some emoji, such as flags, are stored as several characters joined together, and `length` counts each of them. The emoji in this question's tests are single ones, but it is worth asking about.

The query reads every row once, so its time grows with the table. An ordinary index on `message` doesn't help, because it is sorted by the text, not by its length. If this filter runs often, index the length itself with an index on `length(message)`, or store the length in a column of its own and index that.

At mid level, get the measure and the boundary right, and explain why the missing message drops out. At senior level, also bring up the index on the length. Then say when it isn't worth it: if most lines are too long, reading the whole table is just as fast.

### Check yourself

1. In step 1, why does the line with the euro signs have more bytes than characters?
2. In step 2, which line does a filter on bytes keep by mistake?
3. In step 3, which single size do `>` and `>=` disagree on?
4. In step 4, why does a missing message drop out, and why does an empty one?
