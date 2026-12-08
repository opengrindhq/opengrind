function finalAmount(principal, rate, periods) {
    return principal * Math.pow(1 + rate / 100, periods);
}
