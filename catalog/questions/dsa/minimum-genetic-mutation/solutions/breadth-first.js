function minMutation(startGene, endGene, bank) {
    if (startGene === endGene) return 0;
    const genes = new Set(bank);
    const seen = new Set([startGene]);
    const queue = [[startGene, 0]];
    let head = 0;
    while (head < queue.length) {
        const [gene, steps] = queue[head++];
        for (let i = 0; i < gene.length; i++) {
            for (const letter of "ACGT") {
                if (letter === gene[i]) continue;
                const next = gene.slice(0, i) + letter + gene.slice(i + 1);
                if (!genes.has(next) || seen.has(next)) continue;
                if (next === endGene) return steps + 1;
                seen.add(next);
                queue.push([next, steps + 1]);
            }
        }
    }
    return -1;
}
