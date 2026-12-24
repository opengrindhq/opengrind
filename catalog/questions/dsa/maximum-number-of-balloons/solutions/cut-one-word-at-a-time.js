/**
 * @param {string} text
 * @return {number}
 */
function maxNumberOfBalloons(text) {
    let letters = [...text];
    let made = 0;
    while (true) {
        const spare = [...letters]; // the letters no copy has used yet
        for (const letter of "balloon") {
            const place = spare.indexOf(letter);
            if (place === -1) {
                return made;
            }
            spare.splice(place, 1); // used: nothing else can take it
        }
        letters = spare;
        made++;
    }
}
