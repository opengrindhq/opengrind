function candyCosts(m, triples) {
    const count = new Array(m + 1).fill(0);
    for (const [left, right, x] of triples) {
        for (let candy = left; candy <= right; candy++) {
            count[candy] += x;
        }
    }
    // Most bought first, and the lower number first when two are bought equally often.
    const order = Array.from({ length: m }, (_, i) => i + 1);
    order.sort((a, b) => count[b] - count[a] || a - b);
    const answer = new Array(m).fill(0);
    for (let cost = 1; cost <= m; cost++) {
        const candy = order[cost - 1];
        answer[candy - 1] = cost;
    }
    return answer;
}
