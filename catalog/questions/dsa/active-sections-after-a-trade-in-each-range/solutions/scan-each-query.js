/**
 * @param {string} s
 * @param {number[][]} queries
 * @return {number[]}
 */
function maxActiveSectionsAfterTrade(s, queries) {
    let total = 0;
    for (const c of s) {
        if (c === "1") total++;
    }
    const answers = [];
    for (const [l, r] of queries) {
        const t = "1" + s.slice(l, r + 1) + "1";
        const blocks = [];  // [character, length] of each block of t
        let i = 0;
        while (i < t.length) {
            let j = i;
            while (j + 1 < t.length && t[j + 1] === t[i]) j++;
            blocks.push([t[i], j - i + 1]);
            i = j + 1;
        }
        let gain = 0;
        // Blocks alternate, so a block of ones in the middle has zeros on both sides.
        for (let k = 1; k < blocks.length - 1; k++) {
            if (blocks[k][0] === "1") {
                const left = blocks[k - 1][1];
                const right = blocks[k + 1][1];
                gain = Math.max(gain, left + right);
            }
        }
        answers.push(total + gain);
    }
    return answers;
}
