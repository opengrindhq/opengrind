function bestDishType(dishes) {
    const counts = new Map();
    let run = 0;
    for (let i = 0; i < dishes.length; i++) {
        const dish = dishes[i];
        // A dish continues a run when it matches its left neighbour.
        run = (i > 0 && dishes[i - 1] === dish) ? run + 1 : 1;
        // In each run, the 1st, 3rd, 5th... dish can be picked.
        if (run % 2 === 1) counts.set(dish, (counts.get(dish) || 0) + 1);
    }

    let best = -1, bestCount = -1;
    for (const [kind, count] of counts) {
        // More picks win. On a tie, the smaller type wins.
        if (count > bestCount || (count === bestCount && kind < best)) {
            best = kind;
            bestCount = count;
        }
    }
    return best;
}
