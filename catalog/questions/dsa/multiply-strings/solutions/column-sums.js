function addPairs(num1, num2, totals) {
    const n = num1.length;
    const m = num2.length;
    for (let i = n - 1; i >= 0; i--) {
        for (let j = m - 1; j >= 0; j--) {
            const a = num1.charCodeAt(i) - 48;
            const b = num2.charCodeAt(j) - 48;
            const product = a * b;
            // The last digits, i = n - 1 and j = m - 1, land in the last column, n + m - 1.
            const column = i + j + 1;
            totals[column] += product;
        }
    }
}

function multiply(num1, num2) {
    const size = num1.length + num2.length;
    const columns = new Array(size).fill(0);
    addPairs(num1, num2, columns);
    // Sweep right to left, carrying the tens of each column into the column on its left.
    for (let k = size - 1; k > 0; k--) {
        const total = columns[k];
        const carry = Math.floor(total / 10);
        columns[k] = total % 10;
        const left = k - 1;
        columns[left] += carry;
    }
    let start = 0;
    while (start < size - 1 && columns[start] === 0) {
        start++;
    }
    return columns.slice(start).join("");
}
