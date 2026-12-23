A sign-up form saved whatever each person typed as their e-mail address. We want the accounts whose address follows all the rules.

<figure data-figure="wanted"></figure>

The hard part is that an address is one text, but its rules are about different parts of that text.

## Split at the @ and test each part

There is one table and no join, so all the work is in `WHERE`. We first try one pattern on the whole address. Then we cut the address into parts and give each rule its own test.

### Try one pattern on the whole address

A pattern describes what a text must look like. The shortest one asks for an address that ends in `@mailhub.test`.

<figure data-figure="whole-text"></figure>

Most of the rules are about the part before the @. A pattern that only looks at the end can't check them.

### Cut the address at the @

Two SQLite functions do the cutting. `instr(email, '@')` gives the place of the @. `substr(email, start, length)` takes out a piece of the text, and without a length it runs to the end.

<figure data-figure="split"></figure>

From here on, the part before the @ is the **name** and the part after it is the **domain**. Watch the account with no @. Its name would have a length below zero, and SQLite gives an empty text for that.

### Compare the domain exactly

The rule allows one domain, in lower case. So we need no pattern here, only `=`.

<figure data-figure="domain"></figure>

One test, `instr(email, '@') > 1`, covers two mistakes: no @ at all, and nothing before the @.

A pattern that looks for `mailhub.test` anywhere after the @ is tempting too. Here it is on accounts whose domains are too long.

<figure data-figure="domain-end"></figure>

`=` also settles an address with two @ signs, such as `ren@ko@mailhub.test`. `instr` finds the first @, so the domain is `ko@mailhub.test`, which is not equal to `mailhub.test`.

### Look for one bad character

Every character of the name must be a letter, a digit, `_`, `.` or `-`. SQLite's `GLOB` matches a text against a pattern and tells capitals from small letters. In a `GLOB` pattern, square brackets hold a set of characters. The picture writes `set` for our full set, `a-zA-Z0-9_.-`.

<figure data-figure="characters"></figure>

"Every character is allowed" means the same as "no character is not allowed". The second form is the one a pattern can check. In the set, the dash comes last, so it means a plain dash and not a range such as `a-z`.

### Test the first character alone

An address such as `5star@mailhub.test` still gets through. All its characters are allowed, but it starts with a digit. `substr(email, 1, 1)` takes the first character of the whole email, called `first` in the picture. Here are more addresses like it, from other accounts.

<figure data-figure="first-letter"></figure>

### Keep the rows that pass every test

Now we put the tests together on our own accounts.

<figure data-figure="answer"></figure>

A `NULL` address would be dropped without any test of its own. We still write `email IS NOT NULL`, so that a reader sees the rule.

Here is the whole query.

```sql
SELECT account_id, email
FROM mail_accounts
WHERE email IS NOT NULL
  AND instr(email, '@') > 1
  AND substr(email, 1, 1) GLOB '[a-zA-Z]'
  AND substr(email, 1, instr(email, '@') - 1) NOT GLOB '*[^a-zA-Z0-9_.-]*'
  AND substr(email, instr(email, '@') + 1) = 'mailhub.test'
ORDER BY account_id;
```

### In the interview

Say the rules first, and which part of the address each one is about. Then say you will cut at the @ and write one test for each rule.

Test it on addresses that each break one rule. Try a digit first, a plus sign, a space, a longer domain and a domain in capitals. Then try `mailhub.test` with no @, an address that starts with @, two @ signs, an empty text and `NULL`.

Many databases can also match a regular expression, a pattern language that can say "one or more of these characters". There the name and the domain fit in one pattern. SQLite has no regular expressions unless you add them, so ask which database you are writing for.

The query reads every row once and does a little work on each address. `account_id` is the primary key, so the rows can be read in that order and need no sort. A normal index on `email` sorts addresses by how they begin, so it can't lead to a domain at the end.

At mid level, get every rule right and explain the search for a bad character. At senior level, also say where the check belongs. Test the address when it is saved, so that bad ones never reach the table. If the domain is searched often, store it in its own column with an index.

### Check yourself

1. Which three bad addresses does `LIKE '%@mailhub.test'` keep, and why?
2. What are the name and the domain of an address with no @?
3. Why does `mailhub.test` pass the domain test, and which test stops it?
4. Why does a set followed by `*` let `sam+ads` through?
5. Why does the first character need a test of its own?
6. What do the tests give for a `NULL` address, and what does `WHERE` do with it?
