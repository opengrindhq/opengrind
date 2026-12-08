function smallestUnreachable(arr) {
    let reach = 0;
    for (const a of arr) {
        if (a > reach + 1) break;
        reach += a;
    }
    return reach + 1;
}
