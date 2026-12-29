function sumExcludingSelf(arr) {
    let total = 0;
    for (let i = 0; i < arr.length; i++) total += arr[i];
    const out = [];
    for (let i = 0; i < arr.length; i++) {
        const others = total - arr[i];
        out.push(others);
    }
    return out;
}
