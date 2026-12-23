function addOperators(num, target) {
    const signs = ["", "+", "-", "*"];
    const found = [];
    const total = 4 ** (num.length - 1);
    // Written in base 4, choice has one digit for each gap: nothing, +, - or *.
    for (let choice = 0; choice < total; choice++) {
        const joins = new Array(num.length - 1);
        for (let gap = joins.length - 1, left = choice; gap >= 0; gap--) {
            joins[gap] = signs[left % 4];
            left = Math.floor(left / 4);
        }
        let expr = num[0];
        for (let gap = 0; gap < joins.length; gap++) expr += joins[gap] + num[gap + 1];
        if (expr.split(/[-+*]/).some((part) => part.length > 1 && part[0] === "0")) continue;
        const value = eval(expr); // only digits and + - * appear here
        if (value === target) found.push(expr);
    }
    return found;
}
