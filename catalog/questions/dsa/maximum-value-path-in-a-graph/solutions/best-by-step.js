function maxValuePath(values, edges, k) {
    const n = values.length;
    const incoming = Array.from({ length: n }, () => []);
    for (const [u, v] of edges) incoming[v].push(u);
    let bestEnd = values.slice();
    let answer = Math.max(...values);
    for (let step = 0; step < k; step++) {
        const nextEnd = new Array(n).fill(null);
        for (let v = 0; v < n; v++) {
            let bestIn = null;
            for (const u of incoming[v]) {
                if (bestEnd[u] !== null && (bestIn === null || bestEnd[u] > bestIn)) bestIn = bestEnd[u];
            }
            if (bestIn !== null) {
                nextEnd[v] = values[v] + bestIn;
                answer = Math.max(answer, nextEnd[v]);
            }
        }
        bestEnd = nextEnd;
    }
    return answer;
}
