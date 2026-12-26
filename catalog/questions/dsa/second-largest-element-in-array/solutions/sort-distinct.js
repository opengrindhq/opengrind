function secondLargest(arr) {
    const distinct = [...new Set(arr)].sort((a, b) => a - b);
    return distinct.length >= 2 ? distinct[distinct.length - 2] : -1;
}
