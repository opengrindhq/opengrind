class ProductOfNumbers {
    // prefix.get(last) is the product of the numbers added since the last zero.
    private List<Long> prefix = new ArrayList<>();

    public ProductOfNumbers() {
        prefix.add(1L);
    }

    public void add(int num) {
        if (num == 0) {
            prefix = new ArrayList<>();
            prefix.add(1L);
        } else {
            prefix.add(prefix.get(prefix.size() - 1) * num);
        }
    }

    public int getProduct(int k) {
        // A window longer than the numbers since the last zero holds the zero.
        if (k >= prefix.size()) {
            return 0;
        }
        return (int) (prefix.get(prefix.size() - 1) / prefix.get(prefix.size() - 1 - k));
    }
}
