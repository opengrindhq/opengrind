/**
 * @param {number[]} regular
 * @param {number[]} express
 * @param {number} expressCost
 * @return {number[]}
 */
function minCosts(regular, express, expressCost) {
    let regularCost = 0;
    let expressRoute = expressCost;
    const result = [0];
    for (let i = 0; i < regular.length; i++) {
        const newRegular = Math.min(regularCost, expressRoute) + regular[i];
        const newExpress = Math.min(expressRoute, regularCost + expressCost) + express[i];
        regularCost = newRegular;
        expressRoute = newExpress;
        result.push(Math.min(regularCost, expressRoute));
    }
    return result;
}
