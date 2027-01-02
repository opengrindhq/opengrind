function repeatFlags(nums) {
    const n = nums.length;
    const after = new Array(n).fill('0');
    const before = new Array(n).fill('0');
    for (let i = 0; i < n; i++) {
        let right = i + 1;
        while (right < n && nums[right] !== nums[i]) right++;
        if (right < n) after[i] = '1';
        let left = i - 1;
        while (left >= 0 && nums[left] !== nums[i]) left--;
        if (left >= 0) before[i] = '1';
    }
    return [after.join(''), before.join('')];
}
