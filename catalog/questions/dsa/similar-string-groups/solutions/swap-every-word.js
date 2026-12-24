/**
 * @param {string[]} strs
 * @return {number}
 */
function numSimilarGroups(strs) {
    // From each unvisited word, walk to every word one swap away that is in the list, and mark them all.
    const words = new Set(strs);
    const seen = new Set();
    let groups = 0;
    for (const start of strs) {
        if (seen.has(start)) continue;
        groups++;
        seen.add(start);
        const stack = [start];
        while (stack.length > 0) {
            const word = stack.pop();
            const found = [];  // the new friends this word leads to
            const letters = word.split("");
            for (let i = 0; i < letters.length; i++) {
                for (let j = i + 1; j < letters.length; j++) {
                    [letters[i], letters[j]] = [letters[j], letters[i]];
                    const other = letters.join("");
                    if (words.has(other) && !seen.has(other)) {
                        seen.add(other);
                        found.push(other);
                    }
                    [letters[i], letters[j]] = [letters[j], letters[i]];
                }
            }
            stack.push(...found);
        }
    }
    return groups;
}
