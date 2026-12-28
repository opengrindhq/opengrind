function friendRequests(n, restrictions, requests) {
    const group = Array.from({ length: n }, (_, i) => i);  // everyone starts alone, labelled with their own number
    const answer = [];
    for (const [u, v] of requests) {
        const gu = group[u], gv = group[v];
        if (gu === gv) {  // already linked: nothing new
            answer.push(true);
            continue;
        }
        let ok = true;
        for (const [x, y] of restrictions) {
            const gx = group[x], gy = group[y];
            if ((gx === gu && gy === gv) || (gx === gv && gy === gu)) {
                ok = false;  // one person in each group
                break;
            }
        }
        answer.push(ok);
        if (ok) {
            for (let p = 0; p < n; p++) {
                if (group[p] === gv) group[p] = gu;  // the whole group moves
            }
        }
    }
    return answer;
}
