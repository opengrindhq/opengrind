An expression built from lowercase letters, commas and curly braces stands for a set of words. The rules are:

- A lowercase letter stands for the one word made of that letter.
- A group in braces, `{e1,e2,...}`, is a choice. It stands for every word that any of its options stands for. The options are separated by commas, there are at least two, and none is empty. An option can hold letters, groups, or several of them side by side.
- Parts side by side are joined. Take one word from the first part and one from the next, with the first part's word in front. Do this for every such pair.

<figure data-figure="question"></figure>

Given `expression`, return the list of words it stands for. Each word appears once, even when it can be made in more than one way. The list is sorted in the usual order for strings, so a word comes before any longer word that starts with it.

## Constraints

- `1 <= expression.length <= 60`
- `expression` contains only `{`, `}`, `,` and lowercase English letters
- `expression` follows the rules above, and commas appear only inside braces
