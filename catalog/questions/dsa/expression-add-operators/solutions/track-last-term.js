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
                extend(end, expr + "+" + digits, value + operand, operand);
                extend(end, expr + "-" + digits, value - operand, -operand);
                extend(end, expr + "*" + digits, value - last + last * operand, last * operand);
            }
        }
    };

    extend(0, "", 0, 0);
    return found;
}
