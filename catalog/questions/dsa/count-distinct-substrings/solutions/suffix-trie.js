function countDistinctSubstrings(s) {
    const children = new Map();
    let count = 0;
    for (let start = 0; start < s.length; start++) {
        let node = 0;
        for (let i = start; i < s.length; i++) {
            const key = node * 26 + (s.charCodeAt(i) - 97);
            let child = children.get(key);
            if (child === undefined) {
                count++;
                child = count;
                children.set(key, child);
            }
            node = child;
        }
    }
    return count + 1;
}
