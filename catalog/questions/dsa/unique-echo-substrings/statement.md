An echo is a piece of text written twice in a row. The piece `a` gives the echo `aa`, and the piece `te` gives the echo `tete`. The piece can be any length from one letter up. The two copies sit side by side, with nothing between them.

Given a string `text`, count the different echoes in it. An echo counts when it is a substring of `text`: letters next to each other, in order. An echo that appears at several places counts once, and echoes may share letters.

<figure data-figure="question"></figure>

Return that count. If `text` has no echo, return 0.

## Constraints

- `1 <= text.length <= 2000`
- `text` has only lowercase English letters.
