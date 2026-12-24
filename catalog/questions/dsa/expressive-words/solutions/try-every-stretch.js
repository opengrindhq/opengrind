/**
 * @param {string} s
 * @param {string[]} words
 * @return {number}
 */
function expressiveWords(s, words) {
    const split = (text) => {
        const out = [];
        for (const ch of text) {
            if (out.length && out[out.length - 1][0] === ch) {
                out[out.length - 1][1]++;
            } else {
                out.push([ch, 1]);
            }
        }
        return out;
    };
    // built holds the runs before run i, each at the size chosen for it.
    const reach = (runs, built, i) => {
        if (i === runs.length) return built === s;
        const [letter, length] = runs[i];
        const room = s.length - built.length;
        for (let size = length; size <= room; size++) {
            // A run keeps its size, or grows to three letters or more.
            if (size === length || size >= 3) {
                if (reach(runs, built + letter.repeat(size), i + 1)) return true;
            }
        }
        return false;
    };
    let count = 0;
    for (const word of words) {
        if (reach(split(word), "", 0)) count++;
    }
    return count;
}
