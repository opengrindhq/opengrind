function greatestProductPair(arr) {
    const values = new Set(arr);
    let best = -1;
    for (let i = 0; i < arr.length - 1; i++) {
        for (let j = i + 1; j < arr.length; j++) {
            const product = arr[i] * arr[j];
            if (product > best && values.has(product)) best = product;
        }
    }
    return best;
}
