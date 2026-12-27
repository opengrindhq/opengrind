function withinSixDegrees(movies, a, b) {
    if (a === b) return true;
    const moviesOf = new Map(); // each actor's movies, by position
    movies.forEach((cast, i) => {
        for (const actor of cast) {
            if (!moviesOf.has(actor)) moviesOf.set(actor, []);
            moviesOf.get(actor).push(i);
        }
    });
    const opened = new Array(movies.length).fill(false);
    const stepsTo = new Map([[a, 0]]); // everyone reached so far, with their fewest steps from a
    let frontier = [a]; // the actors reached in the round before
    for (let steps = 1; steps <= 6; steps++) {
        const reached = [];
        for (const actor of frontier) {
            for (const i of moviesOf.get(actor) || []) {
                if (opened[i]) continue;
                opened[i] = true;
                for (const other of movies[i]) {
                    if (other === b) return true;
                    if (!stepsTo.has(other)) {
                        stepsTo.set(other, steps);
                        reached.push(other);
                    }
                }
            }
        }
        frontier = reached;
    }
    return false;
}
