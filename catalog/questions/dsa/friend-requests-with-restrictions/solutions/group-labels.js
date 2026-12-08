function friendRequests(n, restrictions, requests) {
    const group = Array.from({ length: n }, (_, i) => i);
    const answer = [];
    for (const [u, v] of requests) {
        const gu = group[u], gv = group[v];
        if (gu === gv) {
            answer.push(true);
            continue;
        }
        let ok = true;
        for (const [x, y] of restrictions) {
            const gx = group[x], gy = group[y];
            if ((gx === gu && gy === gv) || (gx === gv && gy === gu)) {
                ok = false;
                break;
            }
        }
        answer.push(ok);
        if (ok) {
            for (let p = 0; p < n; p++) {
                if (group[p] === gv) group[p] = gu;
            }
        }
    }
    return answer;
}
