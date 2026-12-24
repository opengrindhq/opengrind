## Augment from each boy

A pair that looks fine now can block two pairs later, and nothing in the list warns you.

You could try every choice: each listed pair is formed or not. With 100 listed pairs that is 2¹⁰⁰ choices, far too many.

The quick way is first come, first served. Read the list once and form a pair whenever both people are free. The picture below runs that on the last example. Watch what the first two pairs do to boys 3 and 4.

<figure data-figure="first-come"></figure>

It stops at 2 pairs, but 3 are possible. The list is fine. The mistake is refusing to undo a pair.

### Ask her partner to move

A taken girl is not a dead end. Her partner may have another girl he can pair with. If he moves, she is free.

Can he move? That is the same question, now asked for him. If his other girl is taken too, ask her partner, and so on. So one function, `tryBoy`, calls itself. It answers "can this boy get a girl, moving others if needed?"

Give each boy one turn. The picture below shows all four turns. Watch boy 3: his search passes two taken girls and ends at a free one.

<figure data-figure="make-room"></figure>

At the end of that search, every boy on the route takes the girl he asked for. The route used two old pairs and makes three new ones. That holds for any route from an unpaired boy to a free girl: it always has one more new pair than old. Such a route is called an augmenting path. Finding one from each boy in turn is Kuhn's algorithm.

### Two details the code needs

**Ask each girl once in a turn.** The list `seen` marks them. In example 2, both boys know only girl 1. Boy 2 asks for her, so boy 1 is asked to move. Without `seen` he asks for girl 1 again, is asked to move again, and never stops.

**Start `seen` empty for every new boy.** In the last example, boy 1's turn marks girl 1. Keep that mark, and boy 3 can't even ask for her, so nobody moves. The answer comes out as 2.

### Why the answer is the largest

A turn that works adds one pair, and nobody who had a partner is left without one.

A turn that fails proves something too. Take the boy and every partner his search asked. All the girls they know have been asked, and each is held by one of those partners. So this group has one boy more than it has girls. Whatever pairs you form, one of them is left out.

Later turns can't change that. A search that reaches one of those girls only meets the same group, and finds no free girl. So one turn per boy is enough.

At the end, put the groups of all the boys left out together. They hold as many more boys than girls as there are boys left out. So no set of pairs can leave out fewer.

### Cost

Say there are `k` listed pairs. In one turn each girl is asked at most once, so each listed pair is read at most once. A fresh `seen` takes `m` steps. With `n` turns, the time is O(n × (m + k)), at most about 20,000 steps here.

The lists of girls, the partners, `seen` and the nested calls take O(n + m + k) space.
