function multiply(num1, num2) {
    const n = num1.length;
    const m = num2.length;
    const cells = new Array(n + m).fill(0);
    for (let i = n - 1; i >= 0; i--) {
        for (let j = m - 1; j >= 0; j--) {
            cells[i + j + 1] += (num1.charCodeAt(i) - 48) * (num2.charCodeAt(j) - 48);
        }
    }
    for (let k = n + m - 1; k > 0; k--) {
        cells[k - 1] += Math.floor(cells[k] / 10);
        cells[k] %= 10;
    }
    let start = 0;
    while (start < n + m - 1 && cells[start] === 0) {
        start++;
    }
    return cells.slice(start).join("");
}
