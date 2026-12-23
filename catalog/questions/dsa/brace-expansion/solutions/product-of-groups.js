/**
 * @param {string} s
 * @return {string[]}
 */
function braceExpansion(s) {
    let words = [""];
    let i = 0;
    while (i < s.length) {
        if (s[i] === "{") {
            const end = s.indexOf("}", i);
            const options = s.slice(i + 1, end).split(",");
            // Every word so far is extended by each option of the group.
            const next = [];
            for (const word of words) {
                for (const option of options) {
                    next.push(word + option);
                }
            }
            words = next;
            i = end + 1;
        } else {
            words = words.map((word) => word + s[i]);
            i++;
        }
    }
    words.sort();
    return words;
}
