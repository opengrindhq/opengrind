/**
 * @param {number[][]} properties
 * @return {number}
 */
function numberOfWeakCharacters(properties) {
    // Attack ascending; for equal attacks, defense descending.
    const ordered = [...properties].sort((p, q) => p[0] - q[0] || q[1] - p[1]);
    let weak = 0;
    let bestDefense = 0; // the highest defense among the characters already passed
    for (let i = ordered.length - 1; i >= 0; i--) {
        const defense = ordered[i][1];
        if (defense < bestDefense) weak++;
        bestDefense = Math.max(bestDefense, defense);
    }
    return weak;
}
