/**
 * @param {number[][]} richer
 * @param {number[]} quiet
 * @return {number[]}
 */
function loudAndRich(richer, quiet) {
    const n = quiet.length;
    const above = Array.from({ length: n }, () => []);
    for (const [a, b] of richer) above[b].push(a);
    const answer = [];
    for (let x = 0; x < n; x++) {
        const found = new Array(n).fill(false);
        found[x] = true;
        const group = [x]; // everyone guaranteed at least as rich as x
        let best = x;
        for (const person of group) { // the group grows while we read it
            if (quiet[person] < quiet[best]) best = person;
            for (const a of above[person]) {
                if (!found[a]) {
                    found[a] = true;
                    group.push(a);
                }
            }
        }
        answer.push(best);
    }
    return answer;
}
