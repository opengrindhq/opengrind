function atMost(ordered, limit) {
    let low = 0;
    let high = ordered.length;
    while (low < high) {
        const mid = (low + high) >> 1;
        if (ordered[mid] <= limit) low = mid + 1;
        else high = mid;
    }
    return low;
}

function numberOfPairs(nums1, nums2, diff) {
    const ordered = []; // the gaps of the earlier positions, kept sorted
    let count = 0;
    for (let j = 0; j < nums1.length; j++) {
        const gap = nums1[j] - nums2[j];
        const bound = gap + diff;
        const fits = atMost(ordered, bound); // how many earlier gaps are at most the bound
        count += fits;
        const place = atMost(ordered, gap);
        ordered.splice(place, 0, gap);
    }
    return count;
}
