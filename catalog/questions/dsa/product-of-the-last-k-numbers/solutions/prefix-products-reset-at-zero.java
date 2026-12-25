import java.util.ArrayList;
import java.util.List;

class ProductOfNumbers {
    // prefix.get(i) is the product of the first i numbers added since the last zero.
    private List<Long> prefix = new ArrayList<>();

    public ProductOfNumbers() {
        prefix.add(1L);
    }

    public void add(int num) {
        if (num == 0) {
            prefix = new ArrayList<>();  // nothing can be divided out of 0, so start again
            prefix.add(1L);
        } else {
            prefix.add(prefix.get(prefix.size() - 1) * num);
        }
    }

    public int getProduct(int k) {
        int start = prefix.size() - 1 - k;  // how many numbers since the last zero come before the window
        if (start < 0) {
            return 0;  // the window reaches back to the zero
        }
        long newest = prefix.get(prefix.size() - 1);
        long before = prefix.get(start);  // the product of everything before the window
        return (int) (newest / before);
    }
}
