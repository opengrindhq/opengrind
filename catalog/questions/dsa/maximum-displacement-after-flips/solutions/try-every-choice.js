/**
 * @param {string} commands
 * @param {number} flips
 * @return {number}
 */
function maxDisplacement(commands, flips) {
    const n = commands.length;
    const taken = [];
    let best = 0;

    function walk(i, position, flipsLeft) {
        if (i === n) {
            const distance = Math.abs(position);
            best = Math.max(best, distance);
            return;
        }
        const after = n - i - 1;
        for (const choice of ['flip', 'keep']) {
            const owed = choice === 'flip' ? flipsLeft - 1 : flipsLeft;
            if (owed < 0 || owed > after) continue;
            const forward = (commands[i] === 'S') === (choice === 'keep');
            taken.push(forward ? 'S' : 'R');
            walk(i + 1, position + (forward ? 1 : -1), owed);
            taken.pop();
        }
    }

    walk(0, 0, flips);
    return best;
}
