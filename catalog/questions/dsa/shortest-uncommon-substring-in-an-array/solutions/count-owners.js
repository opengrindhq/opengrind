/**
 * @param {string[]} arr
 * @return {string[]}
 */
function shortestSubstrings(arr) {
    // The distinct substrings of each string, and how many strings contain each one.
    const subs = arr.map((w) => {
        const set = new Set();
        for (let a = 0; a < w.length; a++) {
            for (let b = a + 1; b <= w.length; b++) set.add(w.slice(a, b));
        }
        return set;
    });
    const owners = new Map();
    for (const set of subs) {
        for (const s of set) owners.set(s, (owners.get(s) || 0) + 1);
    }
    return subs.map((set) => {
        // Shortest first, then alphabetical: the first one held by a single string is the answer.
        const cand = [...set].sort((x, y) => (x.length - y.length) || (x < y ? -1 : x > y ? 1 : 0));
        for (const s of cand) {
            if (owners.get(s) === 1) return s;
        }
        return "";
    });
}
