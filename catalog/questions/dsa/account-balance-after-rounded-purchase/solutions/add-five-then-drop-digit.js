function accountBalanceAfterPurchase(purchaseAmount) {
    const rounded = Math.floor((purchaseAmount + 5) / 10) * 10;
    return 100 - rounded;
}
