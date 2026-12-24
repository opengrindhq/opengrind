import java.util.ArrayList;
import java.util.List;

class SparseVector {
    // Only the nonzero entries are kept, as {position, value} pairs.
    private final List<int[]> entries = new ArrayList<>();

    public SparseVector(int[] nums) {
        for (int i = 0; i < nums.length; i++) {
            int x = nums[i];
            if (x != 0) entries.add(new int[]{i, x});
        }
    }

    public int dotProduct(int[] vec) {
        int total = 0;
        for (int[] entry : entries) {
            int i = entry[0], x = entry[1];
            int other = vec[i]; // the entry at the same position
            int product = x * other;
            total += product;
        }
        return total;
    }
}
