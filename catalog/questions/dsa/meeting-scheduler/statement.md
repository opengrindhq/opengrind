Two people each give a list of free slots. A slot `[start, end]` means that person is free from `start` up to, but not including, `end`. The slots of one person never overlap each other, but they may come in any order.

Find the earliest time at which a meeting of `duration` minutes fits inside a slot of both people. Return the meeting as `[start, start + duration]`. If no such meeting fits, return an empty list.

## Constraints

- `1 <= slots1.length, slots2.length <= 10^4`
- `slots1[i].length == 2` and `slots2[i].length == 2`
- `0 <= start < end <= 10^9` for every slot
- `1 <= duration <= 10^6`
