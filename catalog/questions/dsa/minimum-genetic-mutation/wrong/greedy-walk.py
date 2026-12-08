def min_mutation(start_gene: str, end_gene: str, bank: list[str]) -> int:
    # Wrong on purpose: takes the first unused one-letter neighbour in bank order and never backtracks.
    used = set()
    gene = start_gene
    steps = 0
    while gene != end_gene:
        nxt = None
        for candidate in bank:
            if candidate not in used and sum(a != b for a, b in zip(gene, candidate)) == 1:
                nxt = candidate
                break
        if nxt is None:
            return -1
        used.add(nxt)
        gene = nxt
        steps += 1
    return steps
