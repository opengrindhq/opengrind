function candyCosts(m, triples) {
    const diff = new Array(m + 2).fill(0);
    for (const [left, right, x] of triples) {
        diff[left] += x;
        diff[right + 1] -= x;
    }
    const count = new Array(m);
    let running = 0;
    for (let i = 1; i <= m; i++) {
        running += diff[i];
        count[i - 1] = running;
    }
    const order = Array.from({ length: m }, (_, i) => i);
    order.sort((a, b) => count[b] - count[a] || a - b);
    const answer = new Array(m);
    order.forEach((candy, rank) => { answer[candy] = rank + 1; });
    return answer;
}
