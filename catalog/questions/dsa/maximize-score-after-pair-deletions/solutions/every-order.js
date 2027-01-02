/**
 * @param {number[]} nums
 * @return {number}
 */
function maxScore(nums) {
    // The best final score from here, with `rest` still standing and `taken` already removed.
    function explore(rest, taken) {
        if (rest.length <= 2) {
            let final = 0;
            for (const x of taken) final += x;
            return final;
        }
        const last = rest.length - 1;
        let best = null;
        for (const [i, j] of [[0, 1], [last - 1, last], [0, last]]) {
            const first = rest[i], second = rest[j];
            const kept = rest.filter((_, k) => k !== i && k !== j);
            const reached = explore(kept, [...taken, first, second]);
            if (best === null || reached > best) best = reached;
        }
        return best;
    }

    const answer = explore(nums, []);
    return answer;
}
