DNA_GROUPS = ["001", "010", "011", "100"]
RNA_GROUPS = ["001", "010", "011", "101"]


def random_dna(rng):
    parts = ["000"]
    for _ in range(999):
        parts.append(DNA_GROUPS[rng.int(0, 3)])
    return {"s": "".join(parts)}


def random_rna(rng):
    parts = ["111"]
    for _ in range(999):
        parts.append(RNA_GROUPS[rng.int(0, 3)])
    return {"s": "".join(parts)}


def all_t_dna(rng):
    return {"s": "000" + "100" * 999}
