function countCollisions(directions) {
    // Replay the road: any neighboring pair that crashes now stops both cars, and a stopped car acts as S.
    const cars = directions.split('');
    let total = 0;
    let changed = true;
    while (changed) {
        let found = 0;
        for (let i = 0; i + 1 < cars.length; i++) {
            if (cars[i] === 'R' && cars[i + 1] === 'L') {
                found += 2;
            } else if ((cars[i] === 'R' && cars[i + 1] === 'S') || (cars[i] === 'S' && cars[i + 1] === 'L')) {
                found += 1;
            } else {
                continue;
            }
            cars[i] = cars[i + 1] = 'S';
        }
        total += found;
        changed = found > 0;
    }
    return total;
}
