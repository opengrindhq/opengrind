function canChoose(groups, nums) {
    let pos = 0;  // the first index no piece has used or passed
    for (const group of groups) {
        const size = group.length;
        let start = -1;
        for (let s = pos; s + size <= nums.length; s++) {
            let matched = 0;
            while (matched < size && nums[s + matched] === group[matched]) matched++;
            if (matched === size) {
                start = s;
                break;
            }
        }
        if (start < 0) return false;
        pos = start + size;  // the next group begins after this piece
    }
    return true;
}
