function findGCD(nums) {
    const low = Math.min(...nums);
    const high = Math.max(...nums);
    for (let d = low; d > 0; d--) {
        const lowLeft = low % d;
        const highLeft = high % d;
        if (lowLeft === 0 && highLeft === 0) {
            return d;
        }
    }
    return 1;
}
