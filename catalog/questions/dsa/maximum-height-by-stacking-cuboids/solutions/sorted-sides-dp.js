/**
 * @param {number[][]} cuboids
 * @return {number}
 */
function maxHeight(cuboids) {
    const boxes = cuboids
        .map((box) => [...box].sort((p, q) => p - q))
        .sort((x, y) => y[0] - x[0] || y[1] - x[1] || y[2] - x[2]);
    const best = [];
    let answer = 0;
    for (let i = 0; i < boxes.length; i++) {
        const [a, b, c] = boxes[i];
        let under = 0;
        for (let j = 0; j < i; j++) {
            const [aj, bj, cj] = boxes[j];
            if (aj >= a && bj >= b && cj >= c) under = Math.max(under, best[j]);
        }
        best[i] = under + c;
        answer = Math.max(answer, best[i]);
    }
    return answer;
}
