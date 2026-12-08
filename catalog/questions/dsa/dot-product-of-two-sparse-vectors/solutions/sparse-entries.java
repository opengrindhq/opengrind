import java.util.ArrayList;
import java.util.List;

class SparseVector {
    // Only the nonzero entries are kept, as {position, value} pairs.
    private final List<int[]> entries = new ArrayList<>();

    public SparseVector(int[] nums) {
        for (int i = 0; i < nums.length; i++) {
            if (nums[i] != 0) entries.add(new int[]{i, nums[i]});
        }
    }

    public int dotProduct(int[] vec) {
        int total = 0;
        for (int[] e : entries) total += e[1] * vec[e[0]];
        return total;
    }
}
