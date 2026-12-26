function queryResults(limit, queries) {
    const colorOf = new Map();  // ball -> the color it wears now
    const result = [];
    for (const [ball, color] of queries) {
        colorOf.set(ball, color);
        // Read every painted ball again after each query.
        const distinct = new Set(colorOf.values());
        result.push(distinct.size);
    }
    return result;
}
