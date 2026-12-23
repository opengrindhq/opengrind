function evalRPN(tokens) {
    const values = []; // finished values still waiting for an operator, the newest last
    for (const token of tokens) {
        if (token === "+" || token === "-" || token === "*" || token === "/") {
            const right = values.pop(); // finished last, so it is on top
            const left = values.pop();
            let result;
            if (token === "+") result = left + right;
            else if (token === "-") result = left - right;
            else if (token === "*") result = left * right;
            else result = Math.trunc(left / right); // plain division keeps the fraction
            values.push(result);
        } else {
            values.push(parseInt(token, 10));
        }
    }
    return values[values.length - 1];
}
