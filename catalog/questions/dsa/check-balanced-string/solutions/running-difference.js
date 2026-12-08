function isBalanced(num) {
    let difference = 0;
    for (let i = 0; i < num.length; i++) {
        const digit = Number(num[i]);
        difference += i % 2 === 0 ? digit : -digit;
    }
    return difference === 0;
}
