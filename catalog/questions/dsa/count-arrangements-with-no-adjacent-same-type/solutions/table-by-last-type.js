/**
 * @param {number} a
 * @param {number} b
 * @param {number} c
 * @return {number}
 */
function countArrangements(a, b, c) {
    // ways at (x, y, z, t): good rows using x A's, y B's and z C's that end with type t (0 = A, 1 = B, 2 = C), in one flat list.
    const at = (x, y, z, t) => ((x * (b + 1) + y) * (c + 1) + z) * 3 + t;
    const ways = new Array((a + 1) * (b + 1) * (c + 1) * 3).fill(0);
    for (let x = 0; x <= a; x++) {
        for (let y = 0; y <= b; y++) {
            for (let z = 0; z <= c; z++) {
                if (x > 0) ways[at(x, y, z, 0)] = ways[at(x - 1, y, z, 1)] + ways[at(x - 1, y, z, 2)] + (x === 1 && y === 0 && z === 0 ? 1 : 0);
                if (y > 0) ways[at(x, y, z, 1)] = ways[at(x, y - 1, z, 0)] + ways[at(x, y - 1, z, 2)] + (x === 0 && y === 1 && z === 0 ? 1 : 0);
                if (z > 0) ways[at(x, y, z, 2)] = ways[at(x, y, z - 1, 0)] + ways[at(x, y, z - 1, 1)] + (x === 0 && y === 0 && z === 1 ? 1 : 0);
            }
        }
    }
    return ways[at(a, b, c, 0)] + ways[at(a, b, c, 1)] + ways[at(a, b, c, 2)];
}
