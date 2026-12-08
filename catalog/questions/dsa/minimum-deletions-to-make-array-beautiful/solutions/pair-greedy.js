function minDeletion(nums) {
    let kept = 0;
    let deleted = 0;
    let opener = null;
    for (const x of nums) {
        if (kept % 2 === 0) {
            opener = x;
            kept++;
        } else if (x !== opener) {
            kept++;
        } else {
            deleted++;
        }
    }
    if (kept % 2 === 1) deleted++;
    return deleted;
}
