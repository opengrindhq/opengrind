/**
 * @param {number[][]} properties
 * @return {number}
 */
function numberOfWeakCharacters(properties) {
    let weak = 0;
    for (let i = 0; i < properties.length; i++) {
        const [attack, defense] = properties[i];
        for (let j = 0; j < properties.length; j++) {
            const [otherAttack, otherDefense] = properties[j];
            if (otherAttack > attack && otherDefense > defense) {
                weak++; // one winner is enough, so stop looking
                break;
            }
        }
    }
    return weak;
}
