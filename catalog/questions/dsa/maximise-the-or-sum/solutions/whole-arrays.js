function maxOrSum(arr1, arr2) {
    let a = 0;  // the OR of arr1 so far
    let b = 0;  // the OR of arr2 so far
    for (let i = 0; i < arr1.length; i++) {
        a |= arr1[i];
        b |= arr2[i];
    }
    return a + b;
}
