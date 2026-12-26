function largestElement(arr) {
    // A copy, so the caller's array keeps its order. Compare as numbers, not as text.
    const ordered = [...arr].sort((a, b) => a - b);
    const largest = ordered[ordered.length - 1];
    return largest;
}
