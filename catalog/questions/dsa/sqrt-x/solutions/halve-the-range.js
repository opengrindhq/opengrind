function mySqrt(x) {
    let low = 0, high = x, answer = 0;
    while (low <= high) {
        const mid = Math.floor((low + high) / 2);
        const square = mid * mid;
        if (square <= x) {
            answer = mid;
            low = mid + 1;
        } else {
            high = mid - 1;
        }
    }
    return answer;
}
