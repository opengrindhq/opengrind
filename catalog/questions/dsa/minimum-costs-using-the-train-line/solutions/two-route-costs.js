/**
 * @param {number[]} regular
 * @param {number[]} express
 * @param {number} expressCost
 * @return {number[]}
 */
function minCosts(regular, express, expressCost) {
    let onRegular = 0;
    // Being on express at stop 0 means the switch fee is already paid.
    let onExpress = expressCost;
    const result = [0];
    for (let i = 0; i < regular.length; i++) {
        const switched = onRegular + expressCost;
        const newRegular = Math.min(onRegular, onExpress) + regular[i];
        const newExpress = Math.min(onExpress, switched) + express[i];
        onRegular = newRegular;
        onExpress = newExpress;
        result.push(Math.min(onRegular, onExpress));
    }
    return result;
}
