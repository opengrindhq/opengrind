function encodeNumber(num) {
    const bits = [1];  // the number 1 in binary
    for (let value = 2; value <= num + 1; value++) {
        // Add one: the 1s at the end turn to 0, and the digit before them turns to 1.
        let place = bits.length - 1;
        while (place >= 0 && bits[place] === 1) {
            bits[place] = 0;
            place--;
        }
        if (place >= 0) {
            bits[place] = 1;
        } else {
            bits.unshift(1);  // every digit was 1, so the number grows by a digit
        }
    }
    return bits.slice(1).join('');
}
