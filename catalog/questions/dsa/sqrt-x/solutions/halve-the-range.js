function mySqrt(x) {
    let low = 0, high = x, answer = 0;
    while (low <= high) {
        const mid = Math.floor((low + high) / 2);
        if (mid * mid <= x) {
            answer = mid;
            low = mid + 1;
        } else {
            high = mid - 1;
        }
    }
    return answer;
}
