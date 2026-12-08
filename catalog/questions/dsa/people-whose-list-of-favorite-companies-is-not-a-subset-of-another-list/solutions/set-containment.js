/**
 * @param {string[][]} favoriteCompanies
 * @return {number[]}
 */
function peopleIndexes(favoriteCompanies) {
    const sets = favoriteCompanies.map(companies => new Set(companies));
    const result = [];
    for (let i = 0; i < sets.length; i++) {
        const mine = sets[i];
        // Lists are all different, so a list inside another one is always strictly smaller.
        const insideOther = sets.some((other, j) =>
            j !== i && other.size > mine.size && [...mine].every(name => other.has(name)));
        if (!insideOther) result.push(i);
    }
    return result;
}
