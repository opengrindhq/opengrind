function maximumDifferenceParity(arr) {
    const lo = Math.min(...arr);
    const hi = Math.max(...arr);
    return (hi - lo) % 2 === 1 ? "ODD" : "EVEN";
}
