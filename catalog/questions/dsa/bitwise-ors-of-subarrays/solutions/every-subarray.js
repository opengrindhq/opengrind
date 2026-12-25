function subarrayBitwiseOrs(arr) {
    const everything = new Set();
    for (let start = 0; start < arr.length; start++) {
        let acc = 0;
        for (let end = start; end < arr.length; end++) {
            acc |= arr[end];  // the OR of the run from start to end
            everything.add(acc);
        }
    }
    return everything.size;
}
