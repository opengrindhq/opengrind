function lengthLongestPath(listing) {
    let best = 0;
    const lengths = [];   // lengths[d] is the path length of the latest directory at depth d
    const lines = listing.split("\n");
    for (const line of lines) {
        let depth = 0;
        while (depth < line.length && line[depth] === "\t") depth++;
        const name = line.slice(depth);
        lengths.length = depth;
        const length = (depth > 0 ? lengths[depth - 1] + 1 : 0) + name.length;
        if (name.includes(".")) best = Math.max(best, length);
        else lengths.push(length);
    }
    return best;
}
