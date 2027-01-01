function isBalanced(num) {
    let difference = 0; // even total minus odd total, so far
    for (let position = 0; position < num.length; position++) {
        const digit = Number(num[position]);
        const change = position % 2 === 0 ? digit : -digit;
        difference += change;
    }
    return difference === 0;
}
