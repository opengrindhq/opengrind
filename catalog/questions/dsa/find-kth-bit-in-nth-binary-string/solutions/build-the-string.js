function findKthBit(n, k) {
    let text = "0";
    for (let round = 1; round < n; round++) {
        let right_half = "";
        for (let i = text.length - 1; i >= 0; i--) {
            right_half += text[i] === "0" ? "1" : "0";
        }
        text = text + "1" + right_half;
    }
    return text[k - 1];
}
