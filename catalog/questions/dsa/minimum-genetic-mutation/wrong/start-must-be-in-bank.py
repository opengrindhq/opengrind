from collections import deque


def min_mutation(start_gene: str, end_gene: str, bank: list[str]) -> int:
    # Wrong on purpose: treats a start gene missing from the bank as an invalid start.
    if start_gene == end_gene:
        return 0
    genes = set(bank)
    if start_gene not in genes:
        return -1
    seen = {start_gene}
    queue = deque([(start_gene, 0)])
    while queue:
        gene, steps = queue.popleft()
        for i in range(len(gene)):
            for letter in "ACGT":
                if letter == gene[i]:
                    continue
                nxt = gene[:i] + letter + gene[i + 1:]
                if nxt not in genes or nxt in seen:
                    continue
                if nxt == end_gene:
                    return steps + 1
                seen.add(nxt)
                queue.append((nxt, steps + 1))
    return -1
