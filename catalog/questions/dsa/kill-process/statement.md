Picture a family tree of running programs. There are `n` of them, each labelled with a distinct positive integer. Exactly one program is the top of the tree and reports parent 0. Every other program reports one parent among the labels.

Two arrays describe the tree. `pid[i]` is the label of program number i, and `ppid[i]` is the label of that program's parent. Neither array is sorted.

Terminating a program also terminates everything hanging beneath it, at any depth. Given the label `kill`, return every label that ends up terminated, the target included, sorted from smallest to largest.

## Constraints

- `1 <= pid.length == ppid.length <= 100000`
- Every ID in `pid` is distinct and between 1 and 10^9.
- Exactly one entry of `ppid` is 0, and it belongs to the top of the tree. Every other parent label appears in `pid`.
- `kill` is one of the labels in `pid`.
