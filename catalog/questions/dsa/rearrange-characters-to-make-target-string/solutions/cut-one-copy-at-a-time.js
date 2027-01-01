/**
 * @param {string} s
 * @param {string} target
 * @return {number}
 */
function rearrangeCharacters(s, target) {
    let letters = [...s];
    let made = 0;
    while (made < s.length) { // a copy uses at least one letter, so there are never more copies than that
        const spare = [...letters]; // the letters no copy has used yet
        for (const letter of target) {
            const place = spare.indexOf(letter);
            if (place < 0) {
                return made;
            }
            spare.splice(place, 1); // used: nothing else can take it
        }
        letters = spare;
        made++;
    }
    return made;
}
