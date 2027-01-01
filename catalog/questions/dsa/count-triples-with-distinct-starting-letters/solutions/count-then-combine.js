/**
 * @param {string[]} strings
 * @return {number}
 */
function countTriples(strings) {
    const letters = "cakes";
    const counts = [0, 0, 0, 0, 0];
    for (const name of strings) {
        if (name.length === 0) continue;
        const pos = letters.indexOf(name[0]);
        if (pos >= 0) counts[pos]++;
    }
    let total = 0;
    for (let i = 0; i < 5; i++)
        for (let j = i + 1; j < 5; j++)
            for (let k = j + 1; k < 5; k++) {
                const ways = counts[i] * counts[j] * counts[k];
                total += ways;
            }
    return total;
}
