/**
 * @param {string} s
 * @param {string[]} words
 * @param {number[]} costs
 * @return {number[]}
 */
function minCostSplit(s, words, costs) {
    const MOD = 1000000007;
    const n = s.length;

    // The lowest cost of splitting s from start on, and how many splits reach it.
    function cheapestFrom(start) {
        if (start === n) return [0, 1];
        let best = Infinity;
        let ways = 0;
        for (let w = 0; w < words.length; w++) {
            if (!s.startsWith(words[w], start)) continue;
            const end = start + words[w].length;
            const [rest, restWays] = cheapestFrom(end);
            if (rest === Infinity) continue;
            const total = costs[w] + rest;
            if (total < best) {
                best = total;
                ways = restWays;
            } else if (total === best) {
                ways = (ways + restWays) % MOD;
            }
        }
        return [best, ways];
    }

    const answer = cheapestFrom(0);
    if (answer[0] === Infinity) return [-1, 0];
    return answer;
}
