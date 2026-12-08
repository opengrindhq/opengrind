class Trade {
    final String buyId;
    final String sellId;
    final long quantity;
    final long price;

    Trade(String buyId, String sellId, long quantity, long price) {
        this.buyId = buyId;
        this.sellId = sellId;
        this.quantity = quantity;
        this.price = price;
    }

    String line() {
        return buyId + " " + sellId + " " + quantity + "@" + price;
    }
}
