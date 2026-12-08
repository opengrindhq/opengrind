"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_students(rng):
    branches = ["Foundry", "Civil", "Electrical", "Chemical", "foundry", "Foundry Shop"]
    return {"records": [str(i * 7 + 1) + ",Student " + str(i) + "," + branches[rng.int(0, 5)] for i in range(N)]}


def all_foundry(rng):
    return {"records": [str(i * 9 + 3) + ",Pupil " + str(i) + ",Foundry" for i in range(N)]}


def no_foundry(rng):
    branches = ["Civil", "Chemical", "Electrical", "foundry"]
    return {"records": [str(i * 5 + 2) + ",Learner " + str(i) + "," + branches[rng.int(0, 3)] for i in range(N)]}
