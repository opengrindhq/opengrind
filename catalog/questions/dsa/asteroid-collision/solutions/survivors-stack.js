function asteroidCollision(asteroids) {
    const survivors = [];
    for (const asteroid of asteroids) {
        let alive = true;
        while (alive && asteroid < 0 && survivors.length > 0 && survivors[survivors.length - 1] > 0) {
            const top = survivors[survivors.length - 1];
            if (top < -asteroid) {
                survivors.pop();
            } else if (top === -asteroid) {
                survivors.pop();
                alive = false;
            } else {
                alive = false;
            }
        }
        if (alive) survivors.push(asteroid);
    }
    return survivors;
}
