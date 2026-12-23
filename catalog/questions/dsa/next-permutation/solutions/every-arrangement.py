def build(front, rest, made):
    if not rest:
        made.append(front)
        return
    for k in range(len(rest)):
        build(front + [rest[k]], rest[:k] + rest[k + 1:], made)


def next_permutation(nums):
    made = []
    build([], list(nums), made)
    best = None
    for arrangement in made:
        if arrangement > nums and (best is None or arrangement < best):
            best = arrangement
    nums[:] = best if best is not None else sorted(nums)
