function divideByFourInPlace(arr) {
    for (let i = 0; i < arr.length; i++) {
        const q = Math.floor(arr[i] / 4);
        arr[i] = q > 0 ? q : -1;
    }
}
