function sumExcludingSelf(arr) {
    let total = 0;
    for (const x of arr) total += x;
    return arr.map(x => total - x);
}
