function findContentChildren(g, s) {
    const needs = [...g].sort((a, b) => a - b);
    const sizes = [...s].sort((a, b) => a - b);
    let child = 0;
    for (const size of sizes) {
        if (child < needs.length && size >= needs[child]) {
            child++;
        }
    }
    return child;
}
