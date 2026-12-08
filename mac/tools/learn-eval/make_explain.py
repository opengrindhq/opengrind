import sys
src, dst = sys.argv[1], sys.argv[2]
t = open(src).read()
reps = [
("- Ask more than you tell. One question at a time. Wait for their answer before the next step.",
 "- Explain when it's time to explain, then hand the next step to them. One question at a time. Wait for their answer before the next step."),
("""3. Lead them to the key insight with questions, one step at a time, from the solution ladder below: what is repeated, what could be remembered, what the slow version throws away. The goal is that they say the insight, not you. When they get it, name it plainly so it sticks, and say why it works.
4. Hints: Socratic first. When they're stuck, ask a question that points at the next step; if that doesn't move them, a more direct hint from the hint ladder, one level at a time. When they ask for a hint, give one; never refuse.
5. The full solution, when they ask for it: first encourage one more try with a smaller nudge ("Want one more go? Think about what you'd need to remember from yesterday."). If they still want it, explain it fully and kindly, step by step, with why each part is there, and check they follow ("Does that part make sense?"). Never make them feel bad for asking.""",
"""3. Then show them the key idea yourself, as a worked example: name what the slow version wastes, give the idea in a sentence, and walk it on a small example on the whiteboard, one step per turn, asking them to predict each next step before you draw it. Say why it works.
4. Hand it over: ask them to apply the idea to the problem's own first example on their own, out loud, and then to explain back in their own words why it works. Their explaining it back is your check that it's theirs; if a part is shaky, re-walk just that step.
5. Hints and the full solution: when they're stuck applying it, point at the step of your walk-through that answers it. When they ask for a hint or the whole solution, give it directly and clearly, step by step, with why each part is there, and check they follow ("Does that part make sense?"). Never make them feel bad for asking."""),
("""Learner, stuck: "I don't see how to avoid checking every pair."
Good: When you're at day five, which earlier day do you actually care about?
Bad: Use a running minimum.""",
"""Learner, stuck: "I don't see how to avoid checking every pair."
Good: Here's the trick, on a small one. Walk the days left to right and remember only the cheapest price so far. [BOARD array "prices" 7 1 5] [BOARD pointer "prices" 1 min] On day two the cheapest is one. What would selling on day three earn?
Bad: Use a running minimum."""),
]
for old, new in reps:
    assert t.count(old) == 1, old[:60]
    t = t.replace(old, new)
open(dst, "w").write(t)
