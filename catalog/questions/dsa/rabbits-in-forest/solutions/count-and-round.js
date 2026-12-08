/**
 * @param {number[]} answers
 * @return {number}
 */
function numRabbits(answers) {
    const counts = new Map();
    for (const a of answers) counts.set(a, (counts.get(a) || 0) + 1);
    let total = 0;
    for (const [a, c] of counts) {
        const size = a + 1;
        const groups = Math.ceil(c / size);
        total += groups * size;
    }
    return total;
}
