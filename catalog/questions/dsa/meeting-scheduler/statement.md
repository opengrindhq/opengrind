Two people each give a list of free slots. A slot `[start, end]` means the person is free from minute `start` up to, but not including, minute `end`.

The slots of one person never overlap, but one may start exactly where another ends. Treat those as two separate slots. Each list can come in any order.

The picture shows the slots of the fourth example on one time line.

<figure data-figure="question"></figure>

You want to book a meeting of `duration` minutes. It must fit inside one slot of each person. A slot that is exactly `duration` long is enough.

Return the earliest such meeting as `[start, start + duration]`. If no meeting fits, return an empty list.

## Constraints

- `1 <= slots1.length, slots2.length <= 10^4`
- `slots1[i].length == 2` and `slots2[i].length == 2`
- `0 <= start < end <= 10^9` for every slot
- `1 <= duration <= 10^6`
