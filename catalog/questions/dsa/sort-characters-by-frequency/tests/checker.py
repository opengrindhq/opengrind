"""Several rearrangements are right, so this checks what must hold for any correct answer: the output has the same
characters with the same counts as the input; each character's copies form one block; and the blocks' sizes never
go up from one block to the next."""
from collections import Counter


def check(args, expected, actual):
    s = args["s"]
    out = actual
    if type(out) is not str or len(out) != len(s):
        return False
    if Counter(out) != Counter(s):
        return False
    blocks = []
    for i, ch in enumerate(out):
        if i == 0 or out[i - 1] != ch:
            blocks.append(ch)
    if len(blocks) != len(set(out)):
        return False
    sizes = [out.count(ch) for ch in blocks]
    return all(sizes[i] >= sizes[i + 1] for i in range(len(sizes) - 1))
