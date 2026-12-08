function maxMatching(n, m, edges) {
    const adj = Array.from({length: n + 1}, () => []);
    for (const [a, b] of edges) adj[a].push(b);
    const matchGirl = new Array(m + 1).fill(0);

    function tryBoy(boy, seen) {
        for (const girl of adj[boy]) {
            if (seen[girl]) continue;
            seen[girl] = true;
            if (matchGirl[girl] === 0 || tryBoy(matchGirl[girl], seen)) {
                matchGirl[girl] = boy;
                return true;
            }
        }
        return false;
    }

    let result = 0;
    for (let boy = 1; boy <= n; boy++) {
        const seen = new Array(m + 1).fill(false);
        if (tryBoy(boy, seen)) result++;
    }
    return result;
}
