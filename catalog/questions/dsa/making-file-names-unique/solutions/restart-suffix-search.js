function getFolderNames(names) {
    const taken = new Set();
    const result = [];
    for (const name of names) {
        if (!taken.has(name)) {
            taken.add(name);
            result.push(name);
            continue;
        }
        let k = 1;
        let candidate = `${name}(${k})`;
        while (taken.has(candidate)) {
            k++;
            candidate = `${name}(${k})`;
        }
        taken.add(candidate);
        result.push(candidate);
    }
    return result;
}
