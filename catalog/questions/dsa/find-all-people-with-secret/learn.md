## Pattern

Take events in time order, and treat the events that share a time as one small graph to search.

## Key insight

A meeting that is over can't pass the secret on, so each moment can be settled before the next. Within one moment, the secret reaches everyone joined to a person who already knows. One search from all of those people finds them.

## Questions that lead there

1. Show `question`. Who knows the secret at the end? Person 5 learns it, so does person 6?
2. So which meetings have to be settled before which? What does that make you do with the list first?
3. Go through the sorted list once. Does that work? Show `one-pass`, then step through it. Who is missed, and why?
4. What could you do with one moment's meetings so that their order stops mattering? Show `sweeps`, then step through it.
5. When a sweep changes nothing, why can you leave that moment?
6. How many sweeps could a chain of 100,000 meetings at one moment need?
7. Draw only the meetings of one moment. Who hears the secret there? Show `moments`, then step through it.
8. How would you find everyone joined to a person who knows, looking at each meeting only once from each side?
9. At time 4, who has to be on the stack at the start? Show `search`, then step through it.
10. Where does the time go once the search is linear?

## Traps

- **One pass over the sorted list.** Ask: "Two meetings share a time. Does the list order decide who hears?" Let them run `same-moment-reversed`.
- **Ignoring the times.** Ask whether a meeting can pass on something neither person knows yet. Let them run `early-meeting`.
- **Keeping the links of earlier moments.** Ask what is still in the graph when the next moment starts. Let them run `late-friend`.
- **Starting the search from only one person who knows.** Ask who else knew before this moment. Let them run `example-4`.

## Prerequisites

- Sorting records by one field.
- Searching a graph with a stack or a queue, marking each person once.
- Building lists of neighbours from pairs.
