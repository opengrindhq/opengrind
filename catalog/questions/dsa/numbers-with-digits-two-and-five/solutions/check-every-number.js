function digitsTwoFive(limit) {
    const result = [];
    for (let n = 1; n < limit; n++) {
        // no digit besides 2 and 5
        if (/^[25]+$/.test(String(n))) result.push(n);
    }
    return result;
}
