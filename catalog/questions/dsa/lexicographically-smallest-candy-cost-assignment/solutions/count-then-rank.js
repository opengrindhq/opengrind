function candyCosts(m, triples) {
    const diff = new Array(m + 2).fill(0);
    for (const [left, right, x] of triples) {
        diff[left] += x;
        const after = right + 1; // the first candy past the triple
        diff[after] -= x;
    }
    const count = new Array(m + 1).fill(0);
    let total = 0;
    for (let candy = 1; candy <= m; candy++) {
        total += diff[candy];
        count[candy] = total;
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
