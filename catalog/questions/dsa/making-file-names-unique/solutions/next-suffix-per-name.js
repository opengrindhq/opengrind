function getFolderNames(names) {
    const taken = new Set();
    const nextK = new Map(); // the next suffix to try for each base name
    const result = [];
    for (const name of names) {
        if (!taken.has(name)) {
            taken.add(name);
            result.push(name);
            continue;
        }
        const start = nextK.has(name) ? nextK.get(name) : 1;
        let k = start;
        let candidate = `${name}(${k})`;
        while (taken.has(candidate)) {
            k++;
            candidate = `${name}(${k})`;
        }
        nextK.set(name, k + 1);
        taken.add(candidate);
        result.push(candidate);
    }
    return result;
}
