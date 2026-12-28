from itertools import product


def shortest_missing_sequence(rolls: list[int], k: int) -> int:
    length = 1
    while True:
        for seq in product(range(1, k + 1), repeat=length):
            taken = take_in_order(rolls, seq)
            if len(taken) < length:
                return length
        length += 1


def take_in_order(rolls, seq):
    # The positions that give seq's faces, each at its first chance. Stops short if a face runs out.
    taken = []
    for i, roll in enumerate(rolls):
        if roll == seq[len(taken)]:
            taken.append(i)
            if len(taken) == len(seq):
                break
    return taken
