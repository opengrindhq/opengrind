function sumExcludingSelf(arr) {
    const out = [];
    for (let i = 0; i < arr.length; i++) {
        let others = 0;
        for (let j = 0; j < arr.length; j++) {
            if (j !== i) others += arr[j];
        }
        out.push(others);
    }
    return out;
}
