function minTowers(arr) {
    // Every tower is kept whole, from its floor cube up to its top.
    const towers = [];
    for (const cube of arr) {
        // best is the tower with the smallest top that is still larger than the cube.
        let best = -1;
        for (let i = 0; i < towers.length; i++) {
            const top = towers[i].at(-1);
            if (top > cube && (best === -1 || top < towers[best].at(-1))) {
                best = i;
            }
        }
        if (best === -1) {
            // No top is larger, so the cube starts a new tower.
            best = towers.length;
            towers.push([]);
        }
        towers[best].push(cube);
    }
    return towers.length;
}
