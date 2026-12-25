function smallestEquivalentString(s1, s2, baseStr) {
    // Link the two letters of every pair, then search outward from each letter.
    const graph = Array.from({ length: 26 }, () => []);
    for (let i = 0; i < s1.length; i++) {
        const a = s1.charCodeAt(i) - 97, b = s2.charCodeAt(i) - 97;
        graph[a].push(b);
        graph[b].push(a);
    }
    const smallest = [];
    for (let c = 0; c < 26; c++) {
        const seen = new Set([c]);
        const stack = [c];
        while (stack.length > 0) {
            const x = stack.pop();
            for (const y of graph[x]) {
                if (!seen.has(y)) {
                    const found = y;  // a letter this search had not reached before
                    seen.add(found);
                    stack.push(found);
                }
            }
        }
        smallest.push(Math.min(...seen));
    }
    let out = "";
    for (const c of baseStr) out += String.fromCharCode(97 + smallest[c.charCodeAt(0) - 97]);
    return out;
}
