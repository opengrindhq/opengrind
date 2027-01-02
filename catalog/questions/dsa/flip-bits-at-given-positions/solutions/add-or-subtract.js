function flipBits(num, positions) {
    let result = num;
    for (const p of positions) {
        let value = 1;
        for (let i = 1; i < p; i++) value *= 2; // one position up is worth twice as much
        const bit = Math.floor(result / value) % 2;
        let flipped;
        if (bit === 0) flipped = result + value; // 0 becomes 1
        else flipped = result - value; // 1 becomes 0
        result = flipped;
    }
    return result;
}
