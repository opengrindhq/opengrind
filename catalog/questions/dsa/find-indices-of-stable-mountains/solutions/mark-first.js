/**
 * @param {number[]} height
 * @param {number} threshold
 * @return {number[]}
 */
function stableMountains(height, threshold) {
    const tall = [];
    for (const h of height) tall.push(h > threshold);
    const stable = [];
    for (let i = 1; i < height.length; i++) {
        const front = i - 1;
        if (tall[front]) stable.push(i);
    }
    return stable;
}
