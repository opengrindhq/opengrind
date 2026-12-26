function countOperations(num1, num2) {
    let count = 0;
    while (num1 !== 0 && num2 !== 0) {
        let times;
        if (num1 >= num2) {
            // The smaller number fits this many times: one operation for each.
            times = Math.floor(num1 / num2);
            num1 %= num2;
        } else {
            times = Math.floor(num2 / num1);
            num2 %= num1;
        }
        count += times;
    }
    return count;
}
