function maxProductDifference(nums) {
    let big1 = 0, big2 = 0;
    const INF = 1000000000;  // above every allowed value
    let small1 = INF, small2 = INF;
    for (const x of nums) {
        if (x > big1) {
            big2 = big1;
            big1 = x;
        } else if (x > big2) {
            big2 = x;
        }
        if (x < small1) {
            small2 = small1;
            small1 = x;
        } else if (x < small2) {
            small2 = x;
        }
    }
    const bigProduct = big1 * big2;
    const smallProduct = small1 * small2;
    const difference = bigProduct - smallProduct;
    return difference;
}
