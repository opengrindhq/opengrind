function largestUnbuyablePrice(first, second) {
    const can_make = [true];
    let price = 0;
    let in_a_row = 0;
    let answer = 0;
    while (in_a_row < first) {
        price++;
        const without_first = price - first;
        const without_second = price - second;
        const from_first = without_first >= 0 && can_make[without_first];
        const from_second = without_second >= 0 && can_make[without_second];
        can_make.push(from_first || from_second);
        if (can_make[price]) {
            in_a_row++;
        } else {
            in_a_row = 0;
            answer = price;
        }
    }
    return answer;
}
