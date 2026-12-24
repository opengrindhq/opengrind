function maxMatching(n, m, edges) {
    const adj = Array.from({length: n + 1}, () => []);
    for (const [a, b] of edges) adj[a].push(b);
    const matchGirl = new Array(m + 1).fill(0);

    function tryBoy(boy, seen) {
        for (const girl of adj[boy]) {
            if (seen[girl]) continue;
            seen[girl] = true;
            const partner = matchGirl[girl];
            if (partner === 0 || tryBoy(partner, seen)) {
                matchGirl[girl] = boy;
                return true;
            }
        }
        return false;
    }

    let result = 0;
    for (let newcomer = 1; newcomer <= n; newcomer++) {
        const seen = new Array(m + 1).fill(false);
        const paired = tryBoy(newcomer, seen);
        if (paired) result++;
    }
    return result;
}
