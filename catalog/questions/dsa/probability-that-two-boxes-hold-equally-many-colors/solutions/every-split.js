/**
 * @param {number[]} balls
 * @return {number}
 */
function getProbability(balls) {
    const k = balls.length;
    let total = 0;
    for (const count of balls) total += count;
    const n = total / 2;

    const binom = Array.from({ length: total + 1 }, () => new Array(total + 1).fill(0));
    for (let a = 0; a <= total; a++) {
        binom[a][0] = 1;
        for (let b = 1; b <= a; b++) binom[a][b] = binom[a - 1][b - 1] + binom[a - 1][b];
    }

    let same = 0;
    // choice[i]: how many balls of color i go into box one.
    const choice = new Array(k).fill(0);
    while (true) {
        let taken = 0;
        for (const c of choice) taken += c;
        if (taken === n) {
            let ways = 1;
            let d1 = 0;
            let d2 = 0;
            for (let i = 0; i < k; i++) {
                const c = choice[i];
                const count = balls[i];
                ways *= binom[count][c];
                d1 += c > 0 ? 1 : 0;
                d2 += count - c > 0 ? 1 : 0;
            }
            if (d1 === d2) same += ways;
        }
        // The next choice: the last color that can take one more does, and the colors after it go back to 0.
        let color = k - 1;
        while (color >= 0 && choice[color] === balls[color]) choice[color--] = 0;
        if (color < 0) break;
        choice[color]++;
    }
    return same / binom[total][n];
}
