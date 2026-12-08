/**
 * @param {number} mass
 * @param {number[]} asteroids
 * @return {boolean}
 */
function asteroidsDestroyed(mass, asteroids) {
    const order = [...asteroids].sort((a, b) => a - b);
    let current = mass;
    for (const a of order) {
        if (a > current) {
            return false;
        }
        current += a;
    }
    return true;
}
