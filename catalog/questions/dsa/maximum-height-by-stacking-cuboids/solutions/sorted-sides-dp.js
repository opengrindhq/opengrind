/**
 * @param {number[][]} cuboids
 * @return {number}
 */
function maxHeight(cuboids) {
    // Sorting each box's sides makes every turn of a box one fixed triple, smallest side first.
    const boxes = cuboids
        .map((box) => [...box].sort((p, q) => p - q))
        .sort((x, y) => y[0] - x[0] || y[1] - x[1] || y[2] - x[2]);
    const best = []; // best[i]: the tallest stack with boxes[i] on top
    let answer = 0;
    for (let i = 0; i < boxes.length; i++) {
        const [a, b, c] = boxes[i];
        let under = 0; // the tallest stack that can hold this box
        for (let j = 0; j < i; j++) {
            const [aj, bj, cj] = boxes[j];
            if (aj >= a && bj >= b && cj >= c) under = Math.max(under, best[j]);
        }
        const height = under + c;
        best.push(height);
        answer = Math.max(answer, height);
    }
    return answer;
}
