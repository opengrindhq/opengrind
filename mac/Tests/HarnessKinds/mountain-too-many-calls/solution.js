function peak(arr) {
    let i = 0;
    while (arr.get(i) < arr.get(i + 1)) i++;
    return i;
}
