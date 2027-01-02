function divideByFourInPlace(arr) {
    for (let i = 0; i < arr.length; i++) {
        const value = arr[i];
        const quotient = Math.floor(value / 4);
        // Test the quotient, not the value: 1, 2 and 3 also divide to 0.
        arr[i] = quotient > 0 ? quotient : -1;
    }
}
