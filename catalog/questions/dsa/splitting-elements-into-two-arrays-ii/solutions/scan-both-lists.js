function resultArray(nums) {
    const arr1 = [nums[0]], arr2 = [nums[1]];
    for (let i = 2; i < nums.length; i++) {
        const x = nums[i];
        let big1 = 0, big2 = 0;
        for (const y of arr1) {
            if (y > x) big1++;
        }
        for (const y of arr2) {
            if (y > x) big2++;
        }
        if (big1 > big2 || (big1 === big2 && arr1.length <= arr2.length)) {
            arr1.push(x);
        } else {
            arr2.push(x);
        }
    }
    return arr1.concat(arr2);
}
