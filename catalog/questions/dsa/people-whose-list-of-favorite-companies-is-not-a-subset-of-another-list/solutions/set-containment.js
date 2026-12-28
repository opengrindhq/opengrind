/**
 * @param {string[][]} favoriteCompanies
 * @return {number[]}
 */
function peopleIndexes(favoriteCompanies) {
    const sets = favoriteCompanies.map(companies => new Set(companies));
    const result = [];
    for (let i = 0; i < sets.length; i++) {
        const mine = favoriteCompanies[i];
        let holder = -1; // someone whose list holds all of mine
        for (let j = 0; j < sets.length; j++) {
            const other = sets[j];
            // No two lists are the same, so only a longer list can hold all of mine.
            if (j === i || other.size <= mine.length) continue;
            let found = 0;
            for (const name of mine) {
                if (!other.has(name)) break; // one missing name is enough
                found++;
            }
            if (found === mine.length) {
                holder = j;
                break;
            }
        }
        if (holder === -1) result.push(i);
    }
    return result;
}
