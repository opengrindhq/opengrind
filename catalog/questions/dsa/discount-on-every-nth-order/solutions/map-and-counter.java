class Cashier {
    private final int n;
    private final int discount;
    private int served = 0;
    private final Map<Integer, Integer> price = new HashMap<>(); // product ID -> price

    public Cashier(int n, int discount, int[] products, int[] prices) {
        this.n = n;
        this.discount = discount;
        for (int i = 0; i < products.length; i++) price.put(products[i], prices[i]);
    }

    public double getBill(int[] product, int[] amount) {
        served++; // count this customer first, so the first one is number 1
        double bill = 0;
        for (int j = 0; j < product.length; j++) {
            int unit = price.get(product[j]);
            int cost = unit * amount[j];
            bill += cost;
        }
        int remainder = served % n;
        if (remainder == 0) { // served is n, 2n, 3n, ...
            int share = 100 - discount; // the percent still paid
            return bill * share / 100;
        }
        return bill;
    }
}
