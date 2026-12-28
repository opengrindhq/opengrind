/**
 * @param {string[]} arr
 * @return {string[]}
 */
function shortestSubstrings(arr) {
    const answer = [];
    for (let i = 0; i < arr.length; i++) {
        const w = arr[i];
        // Try each length in turn, checking every substring of w against every other string.
        const found = [];
        for (let length = 1; length <= w.length && found.length === 0; length++) {
            for (let start = 0; start + length <= w.length; start++) {
                const end = start + length;
                const sub = w.slice(start, end);
                // The first other string that contains sub, or -1 when none does.
                const holder = arr.findIndex((other, j) => j !== i && other.includes(sub));
                if (holder < 0) found.push(sub);
            }
        }
        found.sort();
        answer.push(found.length > 0 ? found[0] : "");
    }
    return answer;
}
