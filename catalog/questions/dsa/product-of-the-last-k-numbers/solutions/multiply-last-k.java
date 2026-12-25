import java.util.ArrayList;
import java.util.List;

class ProductOfNumbers {
    private final List<Integer> stream = new ArrayList<>();  // every number added

    public void add(int num) {
        stream.add(num);
    }

    public int getProduct(int k) {
        int product = 1;
        for (int i = stream.size() - k; i < stream.size(); i++) {
            product *= stream.get(i);
        }
        return product;
    }
}
