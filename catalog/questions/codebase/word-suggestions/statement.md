You've just joined the team that runs the suggestions under a website's search box. Each search people make is sent to this service, and as someone types, the box asks it for the words they're most likely looking for.

People have reported odd suggestions. The team also needs a way to take words out, and on busy days the service falls behind the typing.

The tests call the `Suggester` class in `{{path:suggester}}`:

- `Suggester()` makes an empty service.
- `{{sig:add}}` counts `count` more searches for the word. A word not seen before starts with `count`.
- `{{sig:count}}` returns how many times the word has been searched in all, or 0 for a word the service doesn't hold.
- `{{sig:suggest}}` returns up to k words that start with `prefix`, in the order the box shows them.

The rules:

- A word is 1 to 40 characters: letters a to z in either case, digits, spaces and hyphens, starting with a letter or a digit. The service keeps letters in lower case, so `Rain` and `rain` are one word, and the box shows `rain`. Spaces and hyphens are kept as sent, so `rain ` with a space at the end, or `a  b` with two spaces, is a word of its own. An add of anything else is ignored, and `count` gives 0 for it.
- A count is a whole number from 1 to 1,000,000. An add with any other count is ignored. In every test a word's total stays below two billion.
- What's typed so far follows the same rules, except that it may be empty or start with any of those characters. Letters in it match in either case. An empty prefix matches every word; a prefix with any other character matches none.
- A word starts with a prefix when its first characters are the prefix. A whole word counts too: typing `rain` can suggest `rain`.
- The most searched words come first. Words with the same count come in alphabetical order, character by character, where a space comes before a hyphen, a hyphen before a digit and a digit before a letter, and a word comes before the longer words that start with it.
- The box has room for 10 suggestions. A k above 10 gives at most 10, a k of 0 or less gives an empty list, and when fewer words match than k asks for, you get all of them.

Run the tests to see where things stand.
