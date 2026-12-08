function removeTrailingZeros(num) {
    let end = num.length;
    while (end > 1 && num[end - 1] === "0") end--;
    return num.slice(0, end);
}
