function lengthLongestPath(listing) {
    let best = 0;
    let names = [];
    const lines = listing.split("\n");
    for (const line of lines) {
        let depth = 0;
        while (depth < line.length && line[depth] === "\t") depth++;
        const name = line.slice(depth);
        names = names.slice(0, depth);
        names.push(name);
        const path = names.join("/");   // the whole path, written out again
        if (name.includes(".")) best = Math.max(best, path.length);
    }
    return best;
}
