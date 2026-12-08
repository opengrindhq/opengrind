function firstBad(n) {
    let v = 1;
    while (!isBadVersion(v)) v++;
    return v;
}
