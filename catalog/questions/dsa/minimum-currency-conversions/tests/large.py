# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def code(i):
    return chr(65 + i // 676) + chr(65 + (i // 26) % 26) + chr(65 + i % 26)


def random_rules(rng):
    pool = [code(i * 88) for i in range(200)]
    frm = [pool[rng.int(0, 199)] for _ in range(N)]
    to = [pool[rng.int(0, 199)] for _ in range(N)]
    return {"from_codes": frm, "to_codes": to, "source": pool[0], "target": pool[199]}


def long_chain(rng):
    # A shuffled chain of every three-letter code. Extra rules only point backward along the chain,
    # so the only way forward is one step at a time.
    order = list(range(17576))
    rng.shuffle(order)
    chain = [code(i) for i in order]
    frm = chain[:-1]
    to = chain[1:]
    while len(frm) < N:
        j = rng.int(1, 17575)
        i = rng.int(0, j - 1)
        frm.append(chain[j])
        to.append(chain[i])
    return {"from_codes": frm, "to_codes": to, "source": chain[0], "target": chain[-1]}


def dense_pool(rng):
    frm = [code(rng.int(0, 17575)) for _ in range(N)]
    to = [code(rng.int(0, 17575)) for _ in range(N)]
    return {"from_codes": frm, "to_codes": to, "source": "AAA", "target": "ZZZ"}
