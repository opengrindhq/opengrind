/**
 * @param {number[]} answers
 * @return {number}
 */
function numRabbits(answers) {
    const ordered = [...answers].sort((x, y) => x - y);
    let total = 0;
    let i = 0;
    while (i < ordered.length) {
        const a = ordered[i];
        let j = i;
        while (j < ordered.length && ordered[j] === a) j++;
        const size = a + 1; // the rabbit itself and its a others
        const count = j - i;
        const groups = Math.ceil(count / size);
        const rabbits = groups * size;
        total += rabbits;
        i = j;
    }
    return total;
}
