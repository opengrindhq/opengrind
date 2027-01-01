function finalAmount(principal, rate, periods) {
    let amount = principal;
    for (let period = 1; period <= periods; period++) {
        const interest = amount * rate / 100;
        amount += interest;
    }
    return amount;
}
