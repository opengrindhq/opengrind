def num_rabbits(answers):
    # Wrong on purpose: one group per distinct reply, however many rabbits gave that reply.
    return sum(a + 1 for a in set(answers))
