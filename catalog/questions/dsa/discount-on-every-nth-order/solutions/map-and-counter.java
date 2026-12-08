class Cashier {
    private final int n;
    private final int discount;
    private int served = 0;
    private final Map<Integer, Integer> price = new HashMap<>();

    public Cashier(int n, int discount, int[] products, int[] prices) {
        this.n = n;
        this.discount = discount;
        for (int i = 0; i < products.length; i++) price.put(products[i], prices[i]);
    }

    public double getBill(int[] product, int[] amount) {
        served++;
        double bill = 0;
        for (int j = 0; j < product.length; j++) bill += (double) price.get(product[j]) * amount[j];
        if (served % n == 0) bill = bill * (100 - discount) / 100.0;
        return bill;
    }
}
