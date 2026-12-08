/**
 * @param {string} date
 * @return {string}
 */
function convertDateToBinary(date) {
    return date
        .split("-")
        .map((part) => parseInt(part, 10).toString(2))
        .join("-");
}
