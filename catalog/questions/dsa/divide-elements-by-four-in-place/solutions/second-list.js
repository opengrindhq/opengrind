function divideByFourInPlace(arr) {
    const result = [];
    for (let i = 0; i < arr.length; i++) {
        const value = arr[i];
        const quotient = Math.floor(value / 4);
        result.push(quotient > 0 ? quotient : -1);
    }
    // Copy into arr itself; "arr = result" would leave the caller's array unchanged.
    for (let i = 0; i < arr.length; i++) {
        arr[i] = result[i];
    }
}
