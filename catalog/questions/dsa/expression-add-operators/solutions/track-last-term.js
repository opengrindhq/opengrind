function addOperators(num, target) {
    const found = [];

    // value: the total so far; last: the last term, which a '*' replaces with its product.
    const extend = (start, expr, value, last) => {
        if (start === num.length) {
            if (value === target) found.push(expr);
            return;
        }
        for (let end = start + 1; end <= num.length; end++) {
            const digits = num.slice(start, end);
            if (digits.length > 1 && digits[0] === "0") break;
            const operand = Number(digits);
            if (start === 0) {
                extend(end, digits, operand, operand);
            } else {
                const plus = value + operand;
                const minus = value - operand;
                const rest = value - last; // the total without its last term
                const product = last * operand;
                const times = rest + product;
                extend(end, expr + "+" + digits, plus, operand);
                extend(end, expr + "-" + digits, minus, -operand);
                extend(end, expr + "*" + digits, times, product);
            }
        }
    };

    extend(0, "", 0, 0);
    return found;
}
