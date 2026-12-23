// A group whose arguments are only t, f and commas: that is always an innermost group.
const INNERMOST = /([&|!]\([tf,]*\))/;

function value(group) {
    const op = group[0];
    const values = group.slice(2, -1).split(",").map((arg) => arg === "t");
    let result;
    if (op === "!") result = !values[0];
    else if (op === "&") result = values.every(Boolean);
    else result = values.some(Boolean);
    return result ? "t" : "f";
}

/**
 * @param {string} expression
 * @return {boolean}
 */
function parseBoolExpr(expression) {
    let s = expression;
    while (s.length > 1) {
        // Cut the string into the text between groups (even places) and innermost groups (odd places).
        const pieces = s.split(INNERMOST);
        // Each group becomes its letter; the text between the groups stays as it is.
        const finished = pieces.map((piece, i) => (i % 2 === 1 ? value(piece) : piece));
        s = finished.join("");
    }
    return s === "t";
}
