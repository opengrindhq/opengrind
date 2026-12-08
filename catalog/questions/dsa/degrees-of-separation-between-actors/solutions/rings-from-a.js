function withinSixDegrees(movies, a, b) {
    if (a === b) return true;
    const moviesOf = new Map();
    movies.forEach((cast, i) => {
        for (const actor of cast) {
            if (!moviesOf.has(actor)) moviesOf.set(actor, []);
            moviesOf.get(actor).push(i);
        }
    });
    const used = new Array(movies.length).fill(false);
    const seen = new Set([a]);
    let frontier = [a];
    for (let round = 0; round < 6; round++) {
        const next = [];
        for (const actor of frontier) {
            for (const i of moviesOf.get(actor) || []) {
                if (used[i]) continue;
                used[i] = true;
                for (const other of movies[i]) {
                    if (other === b) return true;
                    if (!seen.has(other)) {
                        seen.add(other);
                        next.push(other);
                    }
                }
            }
        }
        frontier = next;
    }
    return false;
}
