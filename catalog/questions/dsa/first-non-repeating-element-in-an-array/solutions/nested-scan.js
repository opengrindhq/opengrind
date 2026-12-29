function firstUnique(nums) {
    for (const value of nums) {
        let count = 0;
        for (const other of nums) {  // reads the whole list
            if (other === value) count++;
        }
        if (count === 1) return value;
    }
    return -1;
}
