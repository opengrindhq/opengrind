/**
 * @param {string[]} strings
 * @return {number}
 */
function countTriples(strings) {
    const letters = new Set("cakes");
    const n = strings.length;
    let total = 0;
    for (let i = 0; i < n; i++)
        for (let j = i + 1; j < n; j++)
            for (let k = j + 1; k < n; k++) {
                // An empty name gives undefined, which is not one of the letters.
                const first = strings[i][0], second = strings[j][0], third = strings[k][0];
                const different = first !== second && first !== third && second !== third;
                const fits = different && letters.has(first) && letters.has(second) && letters.has(third);
                if (fits) total++;
            }
    return total;
}
