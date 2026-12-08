/**
 * @param {number[][]} sheets
 * @return {number[]}
 */
function instantScores(sheets) {
    const m = sheets.length;
    const n = sheets[0].length;
    const counts = Array.from({length: n}, () => [0, 0, 0, 0, 0]);
    const last = Array.from({length: n}, () => [-1, -1, -1, -1, -1]);
    const best = new Array(n).fill(0);
    const result = [];
    for (let p = 0; p < m; p++) {
        const row = sheets[p];
        for (let q = 0; q < n; q++) {
            const a = row[q];
            if (a === 0) continue;
            counts[q][a]++;
            last[q][a] = p;
            let top = 0;
            for (let o = 1; o <= 4; o++) {
                if (counts[q][o] === 0) continue;
                if (top === 0 || counts[q][o] > counts[q][top] || (counts[q][o] === counts[q][top] && last[q][o] > last[q][top])) top = o;
            }
            best[q] = top;
        }
        let score = 0;
        for (let q = 0; q < n; q++) if (row[q] !== 0 && row[q] === best[q]) score++;
        result.push(score);
    }
    return result;
}
