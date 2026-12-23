import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

class KthLargest {
    private final int k;
    private final List<Integer> values = new ArrayList<>();

    public KthLargest(int k, int[] nums) {
        this.k = k;
        for (int x : nums) values.add(x);
    }

    public int add(int val) {
        values.add(val);
        values.sort(Collections.reverseOrder());
        return values.get(k - 1);
    }
}
