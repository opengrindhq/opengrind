/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function longestExactDistinct(s, k) {
    let best = 0;
    for (let start = 0; start < s.length; start++) {
        const seen = new Set();
        let shortest = 0; // letters read until there are k different ones
        while (start + shortest < s.length && seen.size < k) {
            seen.add(s[start + shortest]);
            shortest++;
        }
        let longest = shortest;
        if (seen.size < k) break; // the string ran out, and it will for every later start too
        for (let end = start + shortest; end < s.length; end++) {
            seen.add(s[end]);
            if (seen.size > k) break; // every longer one holds this letter too
            longest++;
        }
        best = Math.max(best, longest);
    }
    return best;
}
