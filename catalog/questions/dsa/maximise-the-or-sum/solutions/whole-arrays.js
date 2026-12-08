function maxOrSum(arr1, arr2) {
    let a = 0, b = 0;
    for (const x of arr1) a |= x;
    for (const x of arr2) b |= x;
    return a + b;
}
