## Fill from left to right

Walk the string from left to right. Each time you reach a question mark, choose a letter for it right away.

The letter must differ from the character before it, which has already been settled. It must also differ from the character after it, if that character is a real letter. If the next character is another question mark, leave it alone for now. When you reach that mark, it will check against the letter you just chose.

Only two letters can be ruled out, so one of a, b and c always fits. Take the first one that does.

Take `"a??b"`. The first mark sits after `a`, so it can't be `a`. Its neighbour on the right is another mark, so it becomes `b`. The second mark sits after `b` and before `b`, so it can't be `b`. It becomes `a`. The result is `"abab"`.

The walk looks at each character once and does constant work for each mark, so the time is O(n), where n is the length of the string. The space is O(n) for the output.
