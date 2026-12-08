function isValidSerialization(preorder) {
    let waiting = 1;  // the place for the root
    for (const item of preorder.split(",")) {
        if (waiting === 0) return false;  // an item with nowhere to go
        waiting--;  // this item fills one waiting place
        if (item !== "#") waiting += 2;  // a real value opens places for its two children
    }
    return waiting === 0;
}
