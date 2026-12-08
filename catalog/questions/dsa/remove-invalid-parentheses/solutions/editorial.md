## Try every way to delete parentheses

Each parenthesis is either kept or deleted. Letters always stay. So there is one choice per parenthesis, and with at most 20 parentheses there are at most 2²⁰, about a million, ways to choose.

For each choice, build the string that is left, and check that its parentheses are valid. Valid means that a running count of open parentheses never drops below zero, and ends at zero. Keep the valid strings that used the fewest deletions, and return the distinct ones.

This is correct, but it checks about a million strings, each of up to 25 characters. The time is O(2^p · n) for p parentheses and length n.

## Count the extra parentheses, then search

Scan the string once from left to right, keeping a count of the open parentheses that are still waiting for a close. A closing parenthesis with no waiting open one is an extra. At the end, the open ones still waiting are extra too. Those two counts are the fewest deletions that can work, and every answer deletes exactly those many of each kind.

Now search. Walk the string again, and at each parenthesis choose to delete it, if there are deletions of that kind left to use, or keep it. A kept closing parenthesis is allowed only when an open one is waiting before it. At the end, the search has used exactly the counts, and the balance is zero. Put each result in a set, so each distinct string is returned once.

The search tries only the choices that keep the counts right, so it is much smaller than the full set of choices. The worst case is still O(n · 2^p), but the pruning cuts most of it away, and the space is O(n) for the search plus the answers.

Walk through `a)b(c)d`, the first example. The scan finds one closing parenthesis with nothing to close, after the a. No open parenthesis is left over. So the search must delete exactly one ')'. The only one that can go is the one after a, which leaves `ab(c)d`. The pair around c already matches.
