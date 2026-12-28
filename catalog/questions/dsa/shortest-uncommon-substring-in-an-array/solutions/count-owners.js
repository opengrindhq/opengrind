/**
 * @param {string[]} arr
 * @return {string[]}
 */
function shortestSubstrings(arr) {
    // The distinct substrings of each string, and how many strings contain each one.
    const subs = arr.map((w) => {
        const held = new Set();
        for (let a = 0; a < w.length; a++) {
            for (let b = a + 1; b <= w.length; b++) held.add(w.slice(a, b));
        }
        return held;
    });
    const owners = new Map();
    for (const held of subs) {
        for (const sub of held) owners.set(sub, (owners.get(sub) || 0) + 1);
    }
    return subs.map((mine) => {
        // Shortest first, then alphabetical: the first one held by a single string is the answer.
        const cand = [...mine].sort((x, y) => (x.length - y.length) || (x < y ? -1 : x > y ? 1 : 0));
        for (const sub of cand) {
            const count = owners.get(sub);
            if (count === 1) return sub;
        }
        return "";
    });
}
