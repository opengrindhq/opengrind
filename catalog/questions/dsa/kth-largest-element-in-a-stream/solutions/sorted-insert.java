import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

class KthLargest {
    private final int k;
    private final List<Integer> values = new ArrayList<>();  // smallest first

    public KthLargest(int k, int[] nums) {
        this.k = k;
        for (int x : nums) values.add(x);
        Collections.sort(values);
    }

    public int add(int val) {
        // Binary search for the first position whose value is bigger than val.
        int at = 0, end = values.size();
        while (at < end) {
            int mid = (at + end) / 2;
            if (values.get(mid) <= val) at = mid + 1;
            else end = mid;
        }
        values.add(at, val);
        return values.get(values.size() - k);
    }
}
