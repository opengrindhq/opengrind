function bitwiseComplement(n) {
    const bits = n.toString(2);  // n in binary, with no leading zeros; 0 gives "0"
    const flipped = [];
    for (const bit of bits) {
        const opposite = bit === "0" ? "1" : "0";
        flipped.push(opposite);
    }
    return parseInt(flipped.join(""), 2);
}
