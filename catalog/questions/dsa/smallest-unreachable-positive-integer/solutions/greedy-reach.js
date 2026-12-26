function smallestUnreachable(arr) {
    // Every value from 1 to reach can be made.
    let reach = 0;
    for (const a of arr) {
        // Every later element is at least as big, so none can help make reach + 1.
        if (a > reach + 1) break;
        reach += a;
    }
    return reach + 1;
}
