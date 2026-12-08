/**
 * @param {number[][]} properties
 * @return {number}
 */
function numberOfWeakCharacters(properties) {
    properties.sort((p, q) => p[0] - q[0] || q[1] - p[1]);
    let weak = 0, bestDefense = 0;
    for (let i = properties.length - 1; i >= 0; i--) {
        const defense = properties[i][1];
        if (defense < bestDefense) weak++;
        bestDefense = Math.max(bestDefense, defense);
    }
    return weak;
}
