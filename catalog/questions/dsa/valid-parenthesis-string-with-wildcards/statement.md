You are given a string `s` made only of the characters `(`, `)`, `[`, `]`, `{`, `}` and `X`. Each `X` stands for one bracket of your choice, any of the six. Different `X`'s can become different brackets.

A bracket string is valid when every opening bracket is closed later by a bracket of the same kind, pairs never cross, and no bracket is left without a partner.

<figure data-figure="question"></figure>

Return `True` if you can replace every `X` so that the whole string is valid, and `False` if you can't.

## Constraints

- `1 <= len(s) <= 20`
- `s` contains only the seven characters listed above, and may have no `X` at all.
