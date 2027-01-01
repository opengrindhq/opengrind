function isBalanced(num) {
    const evenDigits = [];
    const oddDigits = [];
    for (let position = 0; position < num.length; position++) {
        const digit = Number(num[position]);
        if (position % 2 === 0) {
            evenDigits.push(digit);
        } else {
            oddDigits.push(digit);
        }
    }
    const evenTotal = evenDigits.reduce((total, digit) => total + digit, 0);
    const oddTotal = oddDigits.reduce((total, digit) => total + digit, 0);
    return evenTotal === oddTotal;
}
