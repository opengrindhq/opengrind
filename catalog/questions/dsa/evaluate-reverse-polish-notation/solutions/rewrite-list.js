function evalRPN(tokens) {
    const rest = [...tokens];
    while (rest.length > 1) {
        let at = 0; // the first operator in what is left
        while (!["+", "-", "*", "/"].includes(rest[at])) at++;
        const operator = rest[at];
        const left = parseInt(rest[at - 2], 10);
        const right = parseInt(rest[at - 1], 10);
        let result;
        if (operator === "+") result = left + right;
        else if (operator === "-") result = left - right;
        else if (operator === "*") result = left * right;
        else result = Math.trunc(left / right); // plain division keeps the fraction
        rest.splice(at - 2, 3, String(result)); // one value takes the place of three tokens
    }
    return parseInt(rest[0], 10);
}
