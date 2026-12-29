function furthestDistanceFromOrigin(moves) {
    const taken = new Array(moves.length).fill('');  // the direction of each step on the walk being tried

    function walk(step, position) {
        if (step === moves.length) {
            const distance = Math.abs(position);
            return distance;
        }
        const choices = moves[step] === '_' ? 'LR' : moves[step];
        let best = 0;
        for (const choice of choices) {
            taken[step] = choice;
            const shift = choice === 'R' ? 1 : -1;
            best = Math.max(best, walk(step + 1, position + shift));
        }
        taken[step] = '';
        return best;
    }

    return walk(0, 0);
}
