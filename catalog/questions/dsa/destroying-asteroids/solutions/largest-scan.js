/**
 * @param {number} mass
 * @param {number[]} asteroids
 * @return {boolean}
 */
function asteroidsDestroyed(mass, asteroids) {
    let current = mass;
    const remaining = asteroids.map((_, i) => i); // positions of the asteroids left
    while (remaining.length > 0) {
        // Look at every asteroid left. Take the largest one the planet can beat right now.
        let best = -1;
        for (const i of remaining) {
            if (asteroids[i] <= current && (best === -1 || asteroids[i] > asteroids[best])) {
                best = i;
            }
        }
        if (best === -1) {
            return false;
        }
        remaining.splice(remaining.indexOf(best), 1);
        current += asteroids[best];
    }
    return true;
}
