/**
 * @param {number[]} answers
 * @return {number}
 */
function numRabbits(answers) {
    const counts = new Map();
    for (const reply of answers) {
        const times = (counts.get(reply) || 0) + 1;
        counts.set(reply, times);
    }
    let total = 0;
    for (const [a, count] of counts) {
        const size = a + 1; // the rabbit itself and its a others
        const groups = Math.ceil(count / size);
        const rabbits = groups * size;
        total += rabbits;
    }
    return total;
}
