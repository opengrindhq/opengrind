## Read each age and count those above 60

The age we need is buried in the middle of a long code. There are no spaces or commas to show where it starts.

What helps is that every code has the same layout. The phone number always takes ten characters and the gender always takes one. So the age always starts at position 11 and ends at position 12. We never have to search for it.

That makes the work for one passenger small:

1. Take the characters at positions 11 and 12.
2. Turn them into one number, so `"61"` becomes 61 and `"05"` becomes 5.
3. If the number is above 60, add one to the count.

The picture below runs this on five passengers. Watch the two blue columns: they are all we read. The passenger aged exactly 60 is the one to look out for.

<figure data-figure="read-ages"></figure>

Taking a fixed run of characters out of a text is called slicing. In Python it is `d[11:13]`. The end, 13, is the first position left out.

### Why it's correct

Each passenger has one code, and we read every code once. So nobody is missed and nobody is counted twice. The two characters are the whole age, so the comparison is made on the real number.

"Strictly older than 60" means above 60, so the test is `age > 60`. Writing `age >= 60` also counts passengers who are exactly 60. On the single code `2222222222F6000` that returns 1, and the answer is 0.

### Why one digit is not enough

It is tempting to look only at the first digit of the age and count when it is above 6. The picture below runs that wrong idea on the same passengers.

<figure data-figure="tens-only"></figure>

Everyone from 61 to 69 has a first digit of 6, and so does someone aged 60. If we count a 6, we wrongly count the 60. If we don't, we miss the others. The second digit settles it, so we need both.

### Cost

For `n` passengers there are `n` codes. Each takes one slice of two characters and one comparison, which is constant work. That is O(n) time. We keep only the current code, its age and the count, so the extra space is O(1).
