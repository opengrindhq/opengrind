function addStrings(a, b) {
    let i = a.length - 1;
    let j = b.length - 1;
    let carry = 0;
    const out = [];
    while (i >= 0 || j >= 0 || carry > 0) {
        const x = i >= 0 ? a.charCodeAt(i) - 48 : 0;
        const y = j >= 0 ? b.charCodeAt(j) - 48 : 0;
        const sum = x + y + carry;
        carry = Math.floor(sum / 10);
        out.push(sum % 10);
        i--;
        j--;
    }
    return out.reverse().join("");
}

function multiply(num1, num2) {
    let total = "0";
    const m = num2.length;
    for (let place = 0; place < m; place++) {
        const digit = num2.charCodeAt(m - 1 - place) - 48;
        let partial = "0";
        for (let copy = 1; copy <= digit; copy++) {
            partial = addStrings(partial, num1);
        }
        // A digit one place further left is worth ten times more: one more zero.
        const shifted = partial + "0".repeat(place);
        total = addStrings(total, shifted);
    }
    let start = 0;
    while (start < total.length - 1 && total[start] === "0") {
        start++;
    }
    return total.slice(start);
}
