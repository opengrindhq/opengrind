/**
 * @param {number[]} groupSizes
 * @return {number[][]}
 */
function groupThePeople(groupSizes) {
    const groups = [];
    // piles.get(s) holds the people still waiting for a group of size s.
    const piles = new Map();
    for (let person = 0; person < groupSizes.length; person++) {
        const size = groupSizes[person];
        if (!piles.has(size)) piles.set(size, []);
        const pile = piles.get(size);
        pile.push(person);
        if (pile.length === size) {
            groups.push(pile);
            piles.set(size, []);
        }
    }
    return groups;
}
