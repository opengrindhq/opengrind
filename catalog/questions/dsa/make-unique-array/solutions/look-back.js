function minRemovals(arr) {
    let removals = 0;
    for (let i = 0; i < arr.length; i++) {
        let extra = false;
        for (let j = 0; j < i; j++) {
            if (arr[j] === arr[i]) { // an earlier copy already stays
                extra = true;
                break;
            }
        }
        if (extra) {
            removals++;
        }
    }
    return removals;
}
