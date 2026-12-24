function intToRoman(num) {
    // Each pair is an entry of its own, so four of one symbol are never needed.
    const table = [
        [1000, "M"], [900, "CM"], [500, "D"], [400, "CD"],
        [100, "C"], [90, "XC"], [50, "L"], [40, "XL"],
        [10, "X"], [9, "IX"], [5, "V"], [4, "IV"], [1, "I"],
    ];
    let out = "";
    for (const [value, symbol] of table) {
        while (num >= value) {
            out += symbol;
            num -= value;
        }
    }
    return out;
}
