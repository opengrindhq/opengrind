function countOccurrences(parent, sub) {
    const m = sub.length;
    const last = parent.length - m; // the last start that leaves room for sub
    let count = 0;
    for (let start = 0; start <= last; start++) {
        let k = 0;
        while (k < m && parent[start + k].toLowerCase() === sub[k].toLowerCase()) k++;
        if (k === m) count++;
    }
    return count;
}
