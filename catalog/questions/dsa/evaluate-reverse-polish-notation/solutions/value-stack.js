function evalRPN(tokens) {
    const values = [];
    for (const t of tokens) {
        if (t === "+" || t === "-" || t === "*" || t === "/") {
            const b = values.pop();
            const a = values.pop();
            if (t === "+") values.push(a + b);
            else if (t === "-") values.push(a - b);
            else if (t === "*") values.push(a * b);
            else values.push(Math.trunc(a / b));
        } else {
            values.push(parseInt(t, 10));
        }
    }
    return values[values.length - 1];
}
