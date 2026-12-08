function findSpecialInteger(arr) {
    const run = Math.floor(arr.length / 4) + 1;
    for (let i = 0; i + run <= arr.length; i++) {
        if (arr[i] === arr[i + run - 1]) return arr[i];
    }
    return -1;
}
