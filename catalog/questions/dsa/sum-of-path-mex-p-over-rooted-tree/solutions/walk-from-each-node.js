const PRIMES = [2, 3, 5, 7];

function covered(value) {
    // Bit i is set when PRIMES[i] divides the value.
    let s = 0;
    for (let i = 0; i < 4; i++) if (value % PRIMES[i] === 0) s |= 1 << i;
    return s;
}

function smallestMissing(s) {
    for (let i = 0; i < 4; i++) if (((s >> i) & 1) === 0) return PRIMES[i];
    return 11;
}

function sumPathMexP(parent, values) {
    const n = values.length;
    const neighbours = Array.from({ length: n }, () => []);
    for (let node = 0; node < n; node++) {
        const par = parent[node];
        if (par >= 0) {
            neighbours[node].push(par);
            neighbours[par].push(node);
        }
    }
    const cover = values.map(covered);
    const answer = [];
    for (let start = 0; start < n; start++) {
        const missing = new Array(n).fill(0);
        const stack = [[start, -1, cover[start]]];
        while (stack.length > 0) {
            const [node, previous, s] = stack.pop();
            missing[node] = smallestMissing(s);
            for (const next of neighbours[node]) {
                if (next !== previous) stack.push([next, node, s | cover[next]]);
            }
        }
        let total = 0;
        for (const prime of missing) total += prime;
        answer.push(total);
    }
    return answer;
}
