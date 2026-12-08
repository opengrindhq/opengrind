function permute(nums) {
    const result = [];
    const path = [];
    const used = new Array(nums.length).fill(false);
    function extend() {
        if (path.length === nums.length) {
            result.push(path.slice());
            return;
        }
        for (let i = 0; i < nums.length; i++) {
            if (!used[i]) {
                used[i] = true;
                path.push(nums[i]);
                extend();
                path.pop();
                used[i] = false;
            }
        }
    }
    extend();
    return result;
}
