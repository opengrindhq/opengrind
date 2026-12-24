function intersect(nums1, nums2) {
    const pool = [...nums2]; // the copies nobody has matched yet
    const result = [];
    for (const value of nums1) {
        const place = pool.indexOf(value);
        if (place !== -1) {
            pool.splice(place, 1); // used: it can't match another copy
            result.push(value);
        }
    }
    return result;
}
