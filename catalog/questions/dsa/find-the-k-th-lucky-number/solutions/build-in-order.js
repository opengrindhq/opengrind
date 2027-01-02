function kthLuckyNumber(k) {
    const lucky = [''];  // place 1 holds the empty start
    let place = 1;
    while (lucky.length <= k) {
        const parent = lucky[place - 1];
        lucky.push(parent + '4');
        lucky.push(parent + '7');
        place += 1;
    }
    return lucky[k];
}
