from collections import deque


def min_mutation(start_gene: str, end_gene: str, bank: list[str]) -> int:
    if start_gene == end_gene:
        return 0
    genes = set(bank)
    seen = {start_gene}
    queue = deque([(start_gene, 0)])
    while queue:
        gene, steps = queue.popleft()
        for i in range(len(gene)):
            tries = [gene[:i] + letter + gene[i + 1:] for letter in "ACGT"]
            for nxt in [made for made in tries if made in genes and made not in seen]:
                if nxt == end_gene:
                    return steps + 1
                seen.add(nxt)
                queue.append((nxt, steps + 1))
    return -1
