function cost(x, parity) {
    let k = 0;
    while (x % 2 !== parity) {
        x = Math.floor(x / 2);
        k++;
    }
    return k;
}

function minHalvingOperations(nums) {
    let startEven = 0, startOdd = 0;
    for (let i = 0; i < nums.length; i++) {
        startEven += cost(nums[i], i % 2);
        startOdd += cost(nums[i], (i + 1) % 2);
    }
    return Math.min(startEven, startOdd);
}
