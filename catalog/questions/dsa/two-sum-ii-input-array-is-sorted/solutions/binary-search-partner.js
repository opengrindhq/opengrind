function twoSum(numbers, target) {
    const n = numbers.length;
    for (let i = 0; i < n; i++) {
        let lo = i + 1, hi = n - 1;
        const want = target - numbers[i];
        while (lo <= hi) {
            const mid = Math.floor((lo + hi) / 2);
            if (numbers[mid] === want) {
                return [i + 1, mid + 1];
            }
            if (numbers[mid] < want) {
                lo = mid + 1;
            } else {
                hi = mid - 1;
            }
        }
    }
    return [];
}
